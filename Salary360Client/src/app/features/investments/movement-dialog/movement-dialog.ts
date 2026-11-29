import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { FieldError } from '../../../shared/field-error/field-error';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { applyCompetenceErrors } from '../../../shared/utils/competence-errors';
import { MovementKind } from '../../../core/investments/enums/movement-kind.enum';
import { InvestmentMovement } from '../../../core/investments/interfaces/investment-movement.interface';
import { InvestmentService } from '../../../core/investments/investment.service';

const MAX_NOTE = 200;
const COMPETENCE_ERROR_FIELDS = ['year', 'month', ''] as const;

@Component({
  selector: 'app-movement-dialog',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Modal,
    MoneyInput,
    MonthYearPicker,
    SegmentedControl,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './movement-dialog.html',
  styleUrl: './movement-dialog.scss',
})
export class MovementDialog {
  private readonly fb = inject(FormBuilder);
  private readonly investments = inject(InvestmentService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly investmentId = input<string | null>(null);
  readonly movement = input<InvestmentMovement | null>(null);
  readonly pendingAmount = input<number | null>(null);

  readonly closed = output<void>();
  readonly saved = output<void>();

  protected readonly saving = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly MaxNote = MAX_NOTE;

  protected readonly form = this.fb.group({
    kind: this.fb.control<MovementKind>(MovementKind.Contribution, {
      nonNullable: true,
      validators: [Validators.required],
    }),
    amount: this.fb.control<number | null>(null, { validators: [Validators.required, Validators.min(0.01)] }),
    competence: this.fb.control<MonthYearValue | null>(null, { validators: [Validators.required] }),
    note: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_NOTE)] }),
  });

  protected readonly kindOptions: SegmentedOption[] = [
    { value: MovementKind.Contribution, labelKey: 'investments.kind.Contribution' },
    { value: MovementKind.Withdrawal, labelKey: 'investments.kind.Withdrawal' },
  ];

  protected readonly title = computed(() =>
    this.translate.instant(this.movement() ? 'investments.movement.editTitle' : 'investments.movement.createTitle'),
  );

  protected readonly showPendingHint = computed(() => {
    const pending = this.pendingAmount();
    return this.movement() === null && pending !== null && pending > 0;
  });

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const current = this.movement();
      if (current) {
        this.form.reset({
          kind: current.kind,
          amount: current.amount,
          competence: { year: current.year, month: current.month },
          note: current.note ?? '',
        });
        return;
      }
      const pending = this.pendingAmount();
      const now = new Date();
      this.form.reset({
        kind: MovementKind.Contribution,
        amount: pending !== null && pending > 0 ? pending : null,
        competence: { year: now.getFullYear(), month: now.getMonth() + 1 },
        note: '',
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
    const investmentId = this.investmentId();
    const value = this.form.getRawValue();
    if (!investmentId || !value.amount || !value.competence) return;

    const payload = {
      kind: value.kind,
      amount: value.amount,
      year: value.competence.year,
      month: value.competence.month,
      note: value.note.trim() || null,
    };
    const current = this.movement();
    const request$ = current
      ? this.investments.updateMovement(investmentId, current.id, payload)
      : this.investments.addMovement(investmentId, payload);

    this.saving.set(true);
    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.saving.set(false);
        this.form.markAsPristine();
        this.toastr.success(this.translate.instant(current ? 'toast.movementUpdated' : 'toast.movementAdded'));
        this.saved.emit();
        this.closed.emit();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
        applyCompetenceErrors(this.form, 'competence', COMPETENCE_ERROR_FIELDS, error);
      },
    });
  }
}