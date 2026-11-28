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
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { FieldError } from '../../../shared/field-error/field-error';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { RateInput } from '../../../shared/rate-input/rate-input';
import { RateInputValue } from '../../../shared/rate-input/interfaces/rate-input-value.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { ToggleSwitch } from '../../../shared/toggle-switch/toggle-switch';
import { AmortizationSystem } from '../enums/amortization-system.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingCostRequest } from '../interfaces/financing-cost-request.interface';
import { FinancingProposalSummary } from '../interfaces/financing-proposal-summary.interface';
import { FinancingService } from '../services/financing.service';

const MAX_INSTITUTION = 100;
const MAX_NOTES = 300;
const MAX_COST_NAME = 100;

@Component({
  selector: 'app-financing-proposal-form-dialog',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Modal,
    Select,
    RateInput,
    MoneyInput,
    ToggleSwitch,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financing-proposal-form-dialog.html',
  styleUrl: './financing-proposal-form-dialog.scss',
})
export class FinancingProposalFormDialog {
  private readonly fb = inject(FormBuilder);
  private readonly financing = inject(FinancingService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly planId = input.required<string>();
  readonly proposal = input<FinancingProposalSummary | null>(null);
  readonly copyCostsFrom = input<FinancingCostRequest[] | null>(null);

  readonly closed = output<void>();
  readonly saved = output<FinancingProposalSummary>();

  protected readonly saving = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly MaxInstitution = MAX_INSTITUTION;
  protected readonly MaxNotes = MAX_NOTES;
  protected readonly MaxCostName = MAX_COST_NAME;

  protected readonly form = this.fb.group({
    institution: this.fb.control('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(MAX_INSTITUTION)],
    }),
    amortizationSystem: this.fb.control<AmortizationSystem>(AmortizationSystem.Price, {
      nonNullable: true,
      validators: [Validators.required],
    }),
    rate: this.fb.control<RateInputValue>(
      { percent: null, kind: 'Annual' },
      { nonNullable: true, validators: [Validators.required] },
    ),
    insurancePercentPerMonth: this.fb.control<number | null>(0, { validators: [Validators.min(0)] }),
    monthlyFee: this.fb.control<number | null>(0, { validators: [Validators.min(0)] }),
    notes: this.fb.control('', { nonNullable: true, validators: [Validators.maxLength(MAX_NOTES)] }),
    costs: this.fb.array([]),
  });

  protected readonly systemOptions = computed<SelectOption[]>(() =>
    Object.values(AmortizationSystem).map((system) => ({
      value: system,
      label: this.translate.instant(`financing.system.${system}`),
    })),
  );

  protected readonly title = computed(() =>
    this.translate.instant(
      this.proposal() ? 'financing.proposals.editTitle' : 'financing.proposals.createTitle',
    ),
  );

  protected get costs(): FormArray {
    return this.form.controls.costs;
  }

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const proposal = this.proposal();
      if (proposal) {
        this.resetFromProposal(proposal);
        return;
      }
      this.resetEmpty(this.copyCostsFrom());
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

  protected addCost(cost?: FinancingCostRequest): void {
    this.costs.push(
      this.fb.group({
        name: this.fb.control(cost?.name ?? '', {
          nonNullable: true,
          validators: [Validators.required, Validators.maxLength(MAX_COST_NAME)],
        }),
        amount: this.fb.control<number | null>(cost?.amount ?? null, {
          validators: [Validators.required, Validators.min(0.01)],
        }),
        financed: this.fb.control(cost?.financed ?? false, { nonNullable: true }),
        countsTowardCet: this.fb.control(cost?.countsTowardCet ?? true, { nonNullable: true }),
      }),
    );
    this.form.markAsDirty();
  }

  protected removeCost(index: number): void {
    this.costs.removeAt(index);
    this.form.markAsDirty();
  }

  protected copyPreviousCosts(): void {
    const previous = this.copyCostsFrom();
    if (!previous?.length) return;
    while (this.costs.length) this.costs.removeAt(0);
    for (const cost of previous) this.addCost(cost);
  }

  protected onInsuranceInput(event: Event): void {
    const element = event.target as HTMLInputElement;
    const cleaned = element.value.replace(/[^\d.,]/g, '').replace(',', '.');
    if (!cleaned) {
      this.form.controls.insurancePercentPerMonth.setValue(null);
      this.form.controls.insurancePercentPerMonth.markAsDirty();
      return;
    }
    const numeric = Number(cleaned);
    if (!Number.isFinite(numeric) || numeric < 0) return;
    this.form.controls.insurancePercentPerMonth.setValue(Math.min(numeric, 100));
    this.form.controls.insurancePercentPerMonth.markAsDirty();
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    const rate = value.rate;
    if (!rate.percent || rate.percent <= 0) {
      this.form.controls.rate.markAsTouched();
      return;
    }

    const costRows = value.costs as Array<{
      name: string;
      amount: number | null;
      financed: boolean;
      countsTowardCet: boolean;
    }>;
    const costs: FinancingCostRequest[] = costRows
      .filter((row) => row.name.trim() && row.amount !== null && row.amount > 0)
      .map((row) => ({
        name: row.name.trim(),
        amount: row.amount!,
        financed: row.financed,
        countsTowardCet: row.countsTowardCet,
      }));

    const payload = {
      institution: value.institution.trim(),
      amortizationSystem: value.amortizationSystem,
      rateKind: rate.kind === 'Monthly' ? RateKind.Monthly : RateKind.Annual,
      ratePercent: rate.percent,
      insurancePercentPerMonth: value.insurancePercentPerMonth ?? 0,
      monthlyFee: value.monthlyFee ?? 0,
      notes: value.notes.trim() || null,
      costs: costs.length > 0 ? costs : null,
    };

    const proposal = this.proposal();
    const request$ = proposal
      ? this.financing.updateProposal(this.planId(), proposal.id, payload)
      : this.financing.addProposal(this.planId(), payload);

    this.saving.set(true);
    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (saved) => {
        this.saving.set(false);
        this.form.markAsPristine();
        this.toastr.success(
          this.translate.instant(
            proposal ? 'toast.financingProposalUpdated' : 'toast.financingProposalCreated',
          ),
        );
        this.saved.emit(saved);
        this.closed.emit();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
      },
    });
  }

  private resetEmpty(copyCosts: FinancingCostRequest[] | null): void {
    while (this.costs.length) this.costs.removeAt(0);
    this.form.reset({
      institution: '',
      amortizationSystem: AmortizationSystem.Price,
      rate: { percent: null, kind: 'Annual' },
      insurancePercentPerMonth: 0,
      monthlyFee: 0,
      notes: '',
    });
    if (copyCosts?.length) {
      for (const cost of copyCosts) this.addCost(cost);
    }
  }

  private resetFromProposal(proposal: FinancingProposalSummary): void {
    while (this.costs.length) this.costs.removeAt(0);
    this.form.reset({
      institution: proposal.institution,
      amortizationSystem: proposal.amortizationSystem,
      rate: {
        percent: proposal.ratePercent,
        kind: proposal.rateKind === RateKind.Monthly ? 'Monthly' : 'Annual',
      },
      insurancePercentPerMonth: proposal.insurancePercentPerMonth,
      monthlyFee: proposal.monthlyFee,
      notes: proposal.notes ?? '',
    });
    for (const cost of proposal.costs) {
      this.addCost({
        name: cost.name,
        amount: cost.amount,
        financed: cost.financed,
        countsTowardCet: cost.countsTowardCet,
      });
    }
    this.form.markAsPristine();
  }
}
