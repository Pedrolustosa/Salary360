import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { ColorSwatchPicker } from '../../../shared/color-swatch-picker/color-swatch-picker';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { FieldError } from '../../../shared/field-error/field-error';
import { IconPicker } from '../../../shared/icon-picker/icon-picker';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { GoalType } from '../enums/goal-type.enum';
import { GoalDetail } from '../interfaces/goal-detail.interface';
import { GoalListItem } from '../interfaces/goal-list-item.interface';
import { GoalService } from '../services/goal.service';
import { applyCompetenceErrors } from '../../../shared/utils/competence-errors';

const MAX_NAME = 100;
const MAX_NOTES = 500;
const DEADLINE_ERROR_FIELDS = ['deadlineYear', 'deadlineMonth', ''] as const;

@Component({
  selector: 'app-goal-form-dialog',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Modal,
    MoneyInput,
    MonthYearPicker,
    Select,
    ColorSwatchPicker,
    IconPicker,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './goal-form-dialog.html',
  styleUrl: './goal-form-dialog.scss',
})
export class GoalFormDialog {
  private readonly fb = inject(FormBuilder);
  private readonly goals = inject(GoalService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly goalId = input<string | null>(null);

  readonly closed = output<void>();
  readonly saved = output<GoalListItem>();

  private readonly now = new Date();

  protected readonly minDeadline: MonthYearValue = {
    year: this.now.getFullYear(),
    month: this.now.getMonth() + 1,
  };
  protected readonly saving = signal(false);
  protected readonly loading = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly editing = signal<GoalDetail | null>(null);
  protected readonly MaxName = MAX_NAME;
  protected readonly MaxNotes = MAX_NOTES;

  protected readonly form = this.fb.group({
    name: this.fb.control('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(MAX_NAME)] }),
    type: this.fb.control<GoalType>(GoalType.Other, { nonNullable: true, validators: [Validators.required] }),
    targetAmount: this.fb.control<number | null>(null, { validators: [Validators.required, Validators.min(0.01)] }),
    initialAmount: this.fb.control<number | null>(0, { validators: [Validators.min(0)] }),
    deadline: this.fb.control<MonthYearValue | null>(null, {
      validators: [Validators.required, (control: AbstractControl) => this.deadlineValidator(control)],
    }),
    colorKey: this.fb.control<CategoryColor>(CategoryColor.Blue, { nonNullable: true, validators: [Validators.required] }),
    iconKey: this.fb.control<CategoryIcon>(CategoryIcon.Banknotes, { nonNullable: true, validators: [Validators.required] }),
    notes: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_NOTES)] }),
  });

  protected readonly typeOptions = computed<SelectOption[]>(() =>
    Object.values(GoalType).map((type) => ({ value: type, label: this.translate.instant(`goals.type.${type}`) })),
  );

  protected readonly title = computed(() =>
    this.translate.instant(this.goalId() ? 'goals.form.editTitle' : 'goals.form.createTitle'),
  );

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const id = this.goalId();
      if (id) {
        this.loadGoal(id);
        return;
      }
      this.editing.set(null);
      this.form.reset({
        name: '',
        type: GoalType.Other,
        targetAmount: null,
        initialAmount: 0,
        deadline: null,
        colorKey: CategoryColor.Blue,
        iconKey: CategoryIcon.Banknotes,
        notes: '',
      });
    });
  }

  protected confirmClose = (): boolean => {
    if (!this.form.dirty) return true;
    this.discardOpen.set(true);
    return false;
  };

  protected discardConfirmed(): void {
    this.discardOpen.set(false);
    this.form.markAsPristine();
    this.closed.emit();
  }

  protected discardCancelled(): void {
    this.discardOpen.set(false);
  }

  protected cancel(): void {
    if (this.form.dirty) {
      this.discardOpen.set(true);
      return;
    }
    this.closed.emit();
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    if (!value.targetAmount || !value.deadline) return;

    const payload = {
      name: value.name.trim(),
      type: value.type,
      targetAmount: value.targetAmount,
      initialAmount: value.initialAmount ?? 0,
      deadlineYear: value.deadline.year,
      deadlineMonth: value.deadline.month,
      colorKey: value.colorKey,
      iconKey: value.iconKey,
      notes: value.notes.trim() || null,
    };
    const id = this.goalId();
    const request$ = id ? this.goals.update(id, payload) : this.goals.create(payload);

    this.saving.set(true);
    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (goal) => {
        this.saving.set(false);
        this.form.markAsPristine();
        this.toastr.success(this.translate.instant(id ? 'toast.goalUpdated' : 'toast.goalCreated'));
        this.saved.emit(goal);
        this.closed.emit();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
        applyCompetenceErrors(this.form, 'deadline', DEADLINE_ERROR_FIELDS, error);
      },
    });
  }

  private deadlineValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value as MonthYearValue | null;
    if (!value) return null;
    const min = this.minDeadline;
    const past = value.year < min.year || (value.year === min.year && value.month < min.month);
    if (!past) return null;
    const current = this.editing();
    if (current && current.deadlineYear === value.year && current.deadlineMonth === value.month) return null;
    return { deadlinePast: true };
  }

  private loadGoal(id: string): void {
    this.loading.set(true);
    this.goals
      .get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (goal) => {
          this.editing.set(goal);
          this.form.reset({
            name: goal.name,
            type: goal.type,
            targetAmount: goal.targetAmount,
            initialAmount: goal.initialAmount,
            deadline: { year: goal.deadlineYear, month: goal.deadlineMonth },
            colorKey: goal.colorKey,
            iconKey: goal.iconKey,
            notes: goal.notes ?? '',
          });
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
          this.toastr.warning(this.translate.instant('goals.states.error'));
          this.closed.emit();
        },
      });
  }
}