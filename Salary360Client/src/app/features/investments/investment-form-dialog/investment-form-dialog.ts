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
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { startWith } from 'rxjs';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { ColorSwatchPicker } from '../../../shared/color-swatch-picker/color-swatch-picker';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { FieldError } from '../../../shared/field-error/field-error';
import { Icon } from '../../../shared/icon';
import { IconPicker } from '../../../shared/icon-picker/icon-picker';
import { Modal } from '../../../shared/modal/modal';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { InvestmentType } from '../../../core/investments/enums/investment-type.enum';
import { InvestmentListItem } from '../../../core/investments/interfaces/investment-list-item.interface';
import { InvestmentService } from '../../../core/investments/investment.service';
import { investmentTypeIcon } from '../utils/investment-type-icon';

const MAX_NAME = 100;
const MAX_INSTITUTION = 100;
const MAX_NOTES = 500;

@Component({
  selector: 'app-investment-form-dialog',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Modal,
    Select,
    Icon,
    ColorSwatchPicker,
    IconPicker,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './investment-form-dialog.html',
  styleUrl: './investment-form-dialog.scss',
})
export class InvestmentFormDialog {
  private readonly fb = inject(FormBuilder);
  private readonly investments = inject(InvestmentService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly investmentId = input<string | null>(null);

  readonly closed = output<void>();
  readonly saved = output<InvestmentListItem>();

  protected readonly saving = signal(false);
  protected readonly loading = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly MaxName = MAX_NAME;
  protected readonly MaxInstitution = MAX_INSTITUTION;
  protected readonly MaxNotes = MAX_NOTES;

  protected readonly form = this.fb.group({
    name: this.fb.control('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(MAX_NAME)] }),
    type: this.fb.control<InvestmentType>(InvestmentType.Other, { nonNullable: true, validators: [Validators.required] }),
    institution: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_INSTITUTION)] }),
    colorKey: this.fb.control<CategoryColor>(CategoryColor.Teal, { nonNullable: true, validators: [Validators.required] }),
    iconKey: this.fb.control<CategoryIcon>(CategoryIcon.Banknotes, { nonNullable: true, validators: [Validators.required] }),
    notes: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_NOTES)] }),
  });

  private readonly selectedType = toSignal(this.form.controls.type.valueChanges.pipe(startWith(this.form.controls.type.value)), {
    initialValue: this.form.controls.type.value,
  });

  protected readonly typeIcon = computed(() => investmentTypeIcon(this.selectedType()));

  protected readonly typeOptions = computed<SelectOption[]>(() =>
    Object.values(InvestmentType).map((type) => ({
      value: type,
      label: this.translate.instant(`investments.type.${type}`),
    })),
  );

  protected readonly title = computed(() =>
    this.translate.instant(this.investmentId() ? 'investments.form.editTitle' : 'investments.form.createTitle'),
  );

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const id = this.investmentId();
      if (id) {
        this.loadInvestment(id);
        return;
      }
      this.form.reset({
        name: '',
        type: InvestmentType.Other,
        institution: '',
        colorKey: CategoryColor.Teal,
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
    const payload = {
      name: value.name.trim(),
      type: value.type,
      institution: value.institution.trim() || null,
      colorKey: value.colorKey,
      iconKey: value.iconKey,
      notes: value.notes.trim() || null,
    };
    const id = this.investmentId();
    const request$ = id ? this.investments.update(id, payload) : this.investments.create(payload);

    this.saving.set(true);
    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (investment) => {
        this.saving.set(false);
        this.form.markAsPristine();
        this.toastr.success(this.translate.instant(id ? 'toast.investmentUpdated' : 'toast.investmentCreated'));
        this.saved.emit(investment);
        this.closed.emit();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
      },
    });
  }

  private loadInvestment(id: string): void {
    this.loading.set(true);
    this.investments
      .get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (investment) => {
          this.form.reset({
            name: investment.name,
            type: investment.type,
            institution: investment.institution ?? '',
            colorKey: investment.colorKey,
            iconKey: investment.iconKey,
            notes: investment.notes ?? '',
          });
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
          this.toastr.warning(this.translate.instant('investments.states.error'));
          this.closed.emit();
        },
      });
  }
}