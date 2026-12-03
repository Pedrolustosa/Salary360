import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import {
  Subject,
  catchError,
  debounceTime,
  distinctUntilChanged,
  map,
  merge,
  of,
  switchMap,
  tap,
} from 'rxjs';
import { LanguageService } from '../../../core/i18n/language.service';
import { AmountPercentInput } from '../../../shared/amount-percent-input/amount-percent-input';
import { DurationInput } from '../../../shared/duration-input/duration-input';
import { Icon } from '../../../shared/icon';
import { LineChart } from '../../../shared/line-chart/line-chart';
import { LineChartDataset } from '../../../shared/line-chart/interfaces/line-chart-dataset.interface';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { RateInput } from '../../../shared/rate-input/rate-input';
import { RateInputValue } from '../../../shared/rate-input/interfaces/rate-input-value.interface';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { Tabs } from '../../../shared/tabs/tabs';
import { TabItem } from '../../../shared/tabs/interfaces/tab-item.interface';
import { ToggleSwitch } from '../../../shared/toggle-switch/toggle-switch';
import { AmortizationSystem } from '../enums/amortization-system.enum';
import { ExtraAmortizationEffect } from '../enums/extra-amortization-effect.enum';
import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingAssetProfile } from '../interfaces/financing-asset-profile.interface';
import { FinancingCostRequest } from '../interfaces/financing-cost-request.interface';
import { FinancingExtraPaymentRequest } from '../interfaces/financing-extra-payment-request.interface';
import { SimulateFinancingRequest } from '../interfaces/simulate-financing-request.interface';
import { SimulationResult } from '../interfaces/simulation-result.interface';
import { FinancingService } from '../services/financing.service';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

type Modality = 'Sac' | 'Price' | 'Compare';
type LoadState = 'idle' | 'loading' | 'success' | 'error' | 'empty';

interface CostRow {
  id: number;
  name: string;
  amount: number | null;
  financed: boolean;
  countsTowardCet: boolean;
}

interface ExtraRow {
  id: number;
  amount: number | null;
  effect: ExtraAmortizationEffect;
  competence: MonthYearValue | null;
}

@Component({
  selector: 'app-financing-simulator-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    SegmentedControl,
    AmountPercentInput,
    DurationInput,
    RateInput,
    MoneyInput,
    MonthYearPicker,
    ToggleSwitch,
    Skeleton,
    LineChart,
    Tabs,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financing-simulator-page.html',
  styleUrl: './financing-simulator-page.scss',
})
export class FinancingSimulatorPage {
  private readonly financing = inject(FinancingService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private nextCostId = 1;
  private nextExtraId = 1;

  protected readonly AmortizationSystem = AmortizationSystem;

  protected readonly assetType = signal<FinancedAssetType>(FinancedAssetType.Property);
  protected readonly assetValue = signal<number | null>(null);
  protected readonly downPayment = signal<number | null>(null);
  protected readonly termMonths = signal<number | null>(360);
  protected readonly rate = signal<RateInputValue>({ percent: 9.5, kind: 'Annual' });
  protected readonly modality = signal<Modality>('Compare');
  protected readonly insurancePercent = signal<number | null>(0);
  protected readonly monthlyFee = signal<number | null>(0);
  protected readonly firstInstallment = signal<MonthYearValue | null>(null);
  protected readonly costs = signal<CostRow[]>([]);
  protected readonly extras = signal<ExtraRow[]>([]);

  protected readonly profiles = signal<FinancingAssetProfile[]>([]);
  protected readonly result = signal<SimulationResult | null>(null);
  protected readonly state = signal<LoadState>('idle');
  protected readonly chartTab = signal('balance');

  protected readonly modalityOptions: SegmentedOption[] = [
    { value: 'Sac', labelKey: 'financing.system.Sac' },
    { value: 'Price', labelKey: 'financing.system.Price' },
    { value: 'Compare', labelKey: 'financing.modality.compare' },
  ];

  protected readonly effectOptions: SegmentedOption[] = [
    { value: ExtraAmortizationEffect.ReduceTerm, labelKey: 'financing.effect.ReduceTerm' },
    { value: ExtraAmortizationEffect.ReduceInstallment, labelKey: 'financing.effect.ReduceInstallment' },
  ];

  protected readonly chartTabs: TabItem[] = [
    { id: 'balance', labelKey: 'financing.charts.balance' },
    { id: 'installment', labelKey: 'financing.charts.installment' },
  ];

  protected readonly assetTypeOptions = computed<SelectOption[]>(() =>
    Object.values(FinancedAssetType).map((type) => ({
      value: type,
      label: this.translate.instant(`financing.assetType.${type}`),
    })),
  );

  protected readonly currentProfile = computed(() =>
    this.profiles().find((profile) => profile.assetType === this.assetType()) ?? null,
  );

  protected readonly suggestedCostOptions = computed<SelectOption[]>(() => {
    const keys = this.currentProfile()?.suggestedCostKeys ?? [];
    return keys.map((key) => ({
      value: key,
      label: this.translate.instant(`financing.suggestedCosts.${key}`),
    }));
  });

  protected readonly systems = computed(() => this.result()?.systems ?? []);

  protected readonly cheaperSystem = computed(
    () => this.result()?.comparison?.cheaperTotalCost ?? null,
  );

  protected readonly chartLabels = computed(() => {
    const primary = this.systems()[0];
    if (!primary) return [];
    return primary.schedule.schedule.map((row) => String(row.number));
  });

  protected readonly balanceDatasets = computed<LineChartDataset[]>(() => this.buildSeries('closingBalance'));
  protected readonly installmentDatasets = computed<LineChartDataset[]>(() =>
    this.buildSeries('totalInstallment'),
  );

  protected readonly moneyTick = (value: number): string =>
    this.privacy.mask(value);

  constructor() {
    this.financing
      .listAssetProfiles()
      .pipe(
        catchError(() => of([] as FinancingAssetProfile[])),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((profiles) => this.profiles.set(profiles));

    const form$ = merge(
      toObservable(this.assetType),
      toObservable(this.assetValue),
      toObservable(this.downPayment),
      toObservable(this.termMonths),
      toObservable(this.rate),
      toObservable(this.modality),
      toObservable(this.insurancePercent),
      toObservable(this.monthlyFee),
      toObservable(this.firstInstallment),
      toObservable(this.costs),
      toObservable(this.extras),
      this.reload$,
    ).pipe(
      map(() => this.buildRequest()),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
    );

    form$
      .pipe(
        tap((request) => {
          if (!request) {
            this.state.set('empty');
            this.result.set(null);
          } else {
            this.state.set('loading');
          }
        }),
        debounceTime(300),
        switchMap((request) => {
          if (!request) return of(null);
          return this.financing.simulate(request).pipe(
            tap((result) => this.financing.storeDraft(request, result)),
            catchError(() => {
              this.state.set('error');
              return of(undefined);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        if (result === undefined) return;
        if (result === null) {
          this.result.set(null);
          this.state.set('empty');
          return;
        }
        this.result.set(result);
        this.state.set('success');
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  protected saveDraft(): void {
    const request = this.buildRequest();
    if (request) this.financing.storeDraft(request, this.result());
    void this.router.navigate(['/financing'], { queryParams: { create: 1 } });
  }

  protected addCost(suggestedKey = ''): void {
    const name = suggestedKey
      ? this.translate.instant(`financing.suggestedCosts.${suggestedKey}`)
      : '';
    this.costs.update((rows) => [
      ...rows,
      {
        id: this.nextCostId++,
        name,
        amount: null,
        financed: false,
        countsTowardCet: true,
      },
    ]);
  }

  protected removeCost(id: number): void {
    this.costs.update((rows) => rows.filter((row) => row.id !== id));
  }

  protected patchCost(id: number, patch: Partial<CostRow>): void {
    this.costs.update((rows) => rows.map((row) => (row.id === id ? { ...row, ...patch } : row)));
  }

  protected addExtra(): void {
    this.extras.update((rows) => [
      ...rows,
      {
        id: this.nextExtraId++,
        amount: null,
        effect: ExtraAmortizationEffect.ReduceTerm,
        competence: this.firstInstallment(),
      },
    ]);
  }

  protected removeExtra(id: number): void {
    this.extras.update((rows) => rows.filter((row) => row.id !== id));
  }

  protected patchExtra(id: number, patch: Partial<ExtraRow>): void {
    this.extras.update((rows) => rows.map((row) => (row.id === id ? { ...row, ...patch } : row)));
  }

  protected onInsuranceInput(event: Event): void {
    const element = event.target as HTMLInputElement;
    const cleaned = element.value.replace(/[^\d.,]/g, '').replace(',', '.');
    if (!cleaned) {
      this.insurancePercent.set(null);
      return;
    }
    const numeric = Number(cleaned);
    if (!Number.isFinite(numeric) || numeric < 0) return;
    this.insurancePercent.set(Math.min(numeric, 100));
  }

  protected money(value: number | null | undefined): string {
    return this.privacy.mask(value);
  }

  protected percent(value: number | null | undefined): string {
    if (value === null || value === undefined || !Number.isFinite(value)) return '—';
    return `${value.toFixed(2)}%`;
  }

  protected insightParams(params: Record<string, unknown>): Record<string, unknown> {
    const mapped: Record<string, unknown> = { ...params };
    for (const [key, value] of Object.entries(params)) {
      if (typeof value === 'number' && (key.includes('amount') || key.includes('difference') || key === 'amount')) {
        mapped[key] = this.privacy.mask(value);
      }
      if (key === 'system' && typeof value === 'string') {
        mapped[key] = this.translate.instant(`financing.system.${value}`);
      }
      if (key === 'cetAnnual' && typeof value === 'number') {
        mapped[key] = `${value.toFixed(2)}%`;
      }
      if ((key === 'percent' || key === 'limit' || key === 'suggested') && typeof value === 'number') {
        mapped[key] = value.toFixed(1);
      }
    }
    return mapped;
  }

  protected isCheaper(system: AmortizationSystem): boolean {
    return this.cheaperSystem() === system;
  }

  private buildRequest(): SimulateFinancingRequest | null {
    const assetValue = this.assetValue();
    const downPayment = this.downPayment() ?? 0;
    const termMonths = this.termMonths();
    const rate = this.rate();
    if (
      assetValue === null ||
      assetValue <= 0 ||
      termMonths === null ||
      termMonths < 1 ||
      rate.percent === null ||
      rate.percent <= 0
    ) {
      return null;
    }

    if (downPayment < 0 || downPayment >= assetValue) return null;

    const modality = this.modality();
    const systems =
      modality === 'Compare'
        ? [AmortizationSystem.Sac, AmortizationSystem.Price]
        : modality === 'Sac'
          ? [AmortizationSystem.Sac]
          : [AmortizationSystem.Price];

    const costs: FinancingCostRequest[] = this.costs()
      .filter((row) => row.name.trim() && row.amount !== null && row.amount > 0)
      .map((row) => ({
        name: row.name.trim(),
        amount: row.amount!,
        financed: row.financed,
        countsTowardCet: row.countsTowardCet,
      }));

    const first = this.firstInstallment();
    const extras: FinancingExtraPaymentRequest[] = this.extras()
      .filter((row) => row.amount !== null && row.amount > 0 && row.competence)
      .map((row) => ({
        amount: row.amount!,
        effect: row.effect,
        year: row.competence!.year,
        month: row.competence!.month,
      }));

    if (extras.length > 0 && !first) return null;

    return {
      assetType: this.assetType(),
      assetValue,
      downPayment,
      termMonths,
      systems,
      rateKind: rate.kind === 'Monthly' ? RateKind.Monthly : RateKind.Annual,
      ratePercent: rate.percent,
      insurancePercentPerMonth: this.insurancePercent() ?? 0,
      monthlyFee: this.monthlyFee() ?? 0,
      costs: costs.length > 0 ? costs : undefined,
      extras: extras.length > 0 ? extras : undefined,
      firstInstallmentYear: first?.year ?? undefined,
      firstInstallmentMonth: first?.month ?? undefined,
      includeIncomeCommitment: true,
    };
  }

  private buildSeries(field: 'closingBalance' | 'totalInstallment'): LineChartDataset[] {
    const colors = ['#059669', '#6366f1'];
    const datasets: LineChartDataset[] = [];

    this.systems().forEach((system, index) => {
      const color = colors[index % colors.length];
      datasets.push({
        label: this.translate.instant(`financing.system.${system.system}`),
        data: system.schedule.schedule.map((row) => row[field]),
        color,
      });

      if (system.schedule.baselineSchedule?.length) {
        datasets.push({
          label: `${this.translate.instant(`financing.system.${system.system}`)} (${this.translate.instant('financing.charts.baseline')})`,
          data: system.schedule.baselineSchedule.map((row) => row[field]),
          color,
          borderDash: [6, 4],
        });
      }
    });

    return datasets;
  }
}
