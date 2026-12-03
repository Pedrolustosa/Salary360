import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EMPTY, catchError, expand, map, reduce, startWith } from 'rxjs';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { FieldError } from '../../../shared/field-error/field-error';
import { Icon } from '../../../shared/icon';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { applyCompetenceErrors } from '../../../shared/utils/competence-errors';
import { InvestmentValuation } from '../../../core/investments/interfaces/investment-valuation.interface';
import { PagedInvestmentValuations } from '../../../core/investments/interfaces/paged-investment-valuations.interface';
import { InvestmentService } from '../../../core/investments/investment.service';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

const COMPETENCE_ERROR_FIELDS = ['year', 'month', ''] as const;
const PAGE_SIZE = 50;

function competenceKey(year: number, month: number): string {
  return `${year}-${month}`;
}

@Component({
  selector: 'app-valuation-dialog',
  imports: [ReactiveFormsModule, TranslatePipe, Modal, MoneyInput, MonthYearPicker, FieldError, ConfirmDialog, Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './valuation-dialog.html',
  styleUrl: './valuation-dialog.scss',
})
export class ValuationDialog {
  private readonly fb = inject(FormBuilder);
  private readonly investments = inject(InvestmentService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  readonly open = input(false);
  readonly investmentId = input<string | null>(null);
  readonly valuation = input<InvestmentValuation | null>(null);
  readonly suggestedValue = input<number | null>(null);

  readonly closed = output<void>();
  readonly saved = output<void>();

  protected readonly saving = signal(false);
  protected readonly discardOpen = signal(false);
  private readonly existing = signal<ReadonlyMap<string, number>>(new Map());

  protected readonly form = this.fb.group({
    competence: this.fb.control<MonthYearValue | null>(null, { validators: [Validators.required] }),
    marketValue: this.fb.control<number | null>(null, { validators: [Validators.required, Validators.min(0)] }),
  });

  private readonly selectedCompetence = toSignal(
    this.form.controls.competence.valueChanges.pipe(startWith(this.form.controls.competence.value)),
    { initialValue: this.form.controls.competence.value },
  );

  protected readonly title = computed(() =>
    this.translate.instant(this.valuation() ? 'investments.valuation.editTitle' : 'investments.valuation.createTitle'),
  );

  protected readonly replacedValue = computed<string | null>(() => {
    if (this.valuation()) return null;
    const competence = this.selectedCompetence();
    if (!competence) return null;
    const value = this.existing().get(competenceKey(competence.year, competence.month));
    return value === undefined ? null : this.privacy.mask(value);
  });

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const current = this.valuation();
      const investmentId = this.investmentId();
      if (current) {
        this.form.reset({
          competence: { year: current.year, month: current.month },
          marketValue: current.marketValue,
        });
        this.form.controls.competence.disable({ emitEvent: false });
        return;
      }
      this.form.controls.competence.enable({ emitEvent: false });
      const now = new Date();
      this.form.reset({
        competence: { year: now.getFullYear(), month: now.getMonth() + 1 },
        marketValue: this.suggestedValue(),
      });
      if (investmentId) this.loadExisting(investmentId);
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
    if (!investmentId || value.marketValue === null || !value.competence) return;

    const current = this.valuation();
    const replacing = current !== null || this.replacedValue() !== null;

    this.saving.set(true);
    this.investments
      .setValuation(investmentId, {
        year: value.competence.year,
        month: value.competence.month,
        marketValue: value.marketValue,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.form.markAsPristine();
          this.toastr.success(this.translate.instant(replacing ? 'toast.valuationUpdated' : 'toast.valuationSaved'));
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

  private loadExisting(investmentId: string): void {
    this.existing.set(new Map());
    const fetchPage = (page: number) =>
      this.investments.listValuations(investmentId, { page, pageSize: PAGE_SIZE });

    fetchPage(1)
      .pipe(
        expand((result: PagedInvestmentValuations) =>
          result.page * result.pageSize < result.totalCount ? fetchPage(result.page + 1) : EMPTY,
        ),
        map((result) => result.items),
        reduce((all, items) => [...all, ...items], [] as InvestmentValuation[]),
        catchError(() => EMPTY),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((items) => {
        this.existing.set(new Map(items.map((item) => [competenceKey(item.year, item.month), item.marketValue])));
      });
  }
}