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
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AmountPercentInput } from '../../../shared/amount-percent-input/amount-percent-input';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { DurationInput } from '../../../shared/duration-input/duration-input';
import { FieldError } from '../../../shared/field-error/field-error';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { GoalListStatus } from '../../goals/enums/goal-list-status.enum';
import { GoalService } from '../../goals/services/goal.service';
import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { FinancingPlanListItem } from '../interfaces/financing-plan-list-item.interface';
import { SimulateFinancingRequest } from '../interfaces/simulate-financing-request.interface';
import { FinancingService } from '../services/financing.service';

const MAX_NAME = 100;
const MAX_NOTES = 500;

@Component({
  selector: 'app-financing-plan-form-dialog',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Modal,
    Select,
    MoneyInput,
    AmountPercentInput,
    DurationInput,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financing-plan-form-dialog.html',
  styleUrl: './financing-plan-form-dialog.scss',
})
export class FinancingPlanFormDialog {
  private readonly fb = inject(FormBuilder);
  private readonly financing = inject(FinancingService);
  private readonly goals = inject(GoalService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly planId = input<string | null>(null);
  readonly draft = input<SimulateFinancingRequest | null>(null);

  readonly closed = output<void>();
  readonly saved = output<FinancingPlanListItem>();

  protected readonly saving = signal(false);
  protected readonly loading = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly MaxName = MAX_NAME;
  protected readonly MaxNotes = MAX_NOTES;
  protected readonly goalOptions = signal<SelectOption[]>([]);

  protected readonly form = this.fb.group({
    name: this.fb.control('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(MAX_NAME)],
    }),
    assetType: this.fb.control<FinancedAssetType>(FinancedAssetType.Property, {
      nonNullable: true,
      validators: [Validators.required],
    }),
    assetValue: this.fb.control<number | null>(null, {
      validators: [Validators.required, Validators.min(0.01)],
    }),
    downPayment: this.fb.control<number | null>(null, { validators: [Validators.min(0)] }),
    termMonths: this.fb.control<number | null>(null, {
      validators: [Validators.required, Validators.min(1)],
    }),
    downPaymentGoalId: this.fb.control('', { nonNullable: true }),
    notes: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_NOTES)] }),
  });

  protected readonly assetTypeOptions = computed<SelectOption[]>(() =>
    Object.values(FinancedAssetType).map((type) => ({
      value: type,
      label: this.translate.instant(`financing.assetType.${type}`),
    })),
  );

  protected readonly title = computed(() =>
    this.translate.instant(this.planId() ? 'financing.form.editPlanTitle' : 'financing.form.createPlanTitle'),
  );

  protected readonly assetValueBase = computed(() => this.form.controls.assetValue.value ?? 0);

  constructor() {
    effect(() => {
      if (!this.open()) return;
      this.loadGoals();
      const id = this.planId();
      if (id) {
        this.loadPlan(id);
        return;
      }
      this.applyDraftOrEmpty(this.draft());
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
    if (!value.assetValue || !value.termMonths) return;

    const payload = {
      name: value.name.trim(),
      assetType: value.assetType,
      assetValue: value.assetValue,
      downPayment: value.downPayment ?? 0,
      termMonths: value.termMonths,
      downPaymentGoalId: value.downPaymentGoalId || null,
      notes: value.notes.trim() || null,
    };

    const id = this.planId();
    const request$ = id ? this.financing.updatePlan(id, payload) : this.financing.createPlan(payload);

    this.saving.set(true);
    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (plan) => {
        this.saving.set(false);
        this.form.markAsPristine();
        if (!id) this.financing.clearDraft();
        this.toastr.success(
          this.translate.instant(id ? 'toast.financingPlanUpdated' : 'toast.financingPlanCreated'),
        );
        this.saved.emit(plan);
        this.closed.emit();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
      },
    });
  }

  private applyDraftOrEmpty(draft: SimulateFinancingRequest | null): void {
    this.form.reset({
      name: '',
      assetType: draft?.assetType ?? FinancedAssetType.Property,
      assetValue: draft?.assetValue ?? null,
      downPayment: draft?.downPayment ?? null,
      termMonths: draft?.termMonths ?? null,
      downPaymentGoalId: '',
      notes: '',
    });
    if (draft) this.form.markAsDirty();
  }

  private loadGoals(): void {
    this.goals
      .list({ status: GoalListStatus.Active, page: 1, pageSize: 100 })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.goalOptions.set([
            { value: '', label: this.translate.instant('financing.form.noGoal') },
            ...result.items.map((goal) => ({ value: goal.id, label: goal.name })),
          ]);
        },
        error: () => {
          this.goalOptions.set([{ value: '', label: this.translate.instant('financing.form.noGoal') }]);
        },
      });
  }

  private loadPlan(id: string): void {
    this.loading.set(true);
    this.financing
      .getPlan(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (plan) => {
          this.form.reset({
            name: plan.name,
            assetType: plan.assetType,
            assetValue: plan.assetValue,
            downPayment: plan.downPayment,
            termMonths: plan.termMonths,
            downPaymentGoalId: plan.downPaymentGoalId ?? '',
            notes: plan.notes ?? '',
          });
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
          this.toastr.warning(this.translate.instant('financing.states.error'));
          this.closed.emit();
        },
      });
  }
}
