import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, catchError, debounceTime, map, merge, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';
import { BarChart } from '../../../shared/bar-chart/bar-chart';
import { BarChartDataset } from '../../../shared/bar-chart/interfaces/bar-chart-dataset.interface';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { DurationInput } from '../../../shared/duration-input/duration-input';
import { Icon } from '../../../shared/icon';
import { LineChart } from '../../../shared/line-chart/line-chart';
import { LineChartDataset } from '../../../shared/line-chart/interfaces/line-chart-dataset.interface';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { Tabs } from '../../../shared/tabs/tabs';
import { TabItem } from '../../../shared/tabs/interfaces/tab-item.interface';
import { categoryColorClasses } from '../../../shared/utils/category-color-classes';
import { categoryIconName } from '../../../shared/utils/category-icon-name';
import { competenceLabel } from '../../../shared/utils/competence-label';
import { InvestmentFormDialog } from '../investment-form-dialog/investment-form-dialog';
import { MovementKind } from '../../../core/investments/enums/movement-kind.enum';
import { InvestmentDetail } from '../../../core/investments/interfaces/investment-detail.interface';
import { InvestmentMovement } from '../../../core/investments/interfaces/investment-movement.interface';
import { InvestmentProjection } from '../../../core/investments/interfaces/investment-projection.interface';
import { InvestmentValuation } from '../../../core/investments/interfaces/investment-valuation.interface';
import { MovementDialog } from '../movement-dialog/movement-dialog';
import { InvestmentService } from '../../../core/investments/investment.service';
import { formatPercent } from '../utils/percent-format';
import { resultTextClass, resultTone } from '../utils/result-tone';
import { ValuationDialog } from '../valuation-dialog/valuation-dialog';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

const DEFAULT_HORIZON = 120;

@Component({
  selector: 'app-investment-detail-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    StatCard,
    LineChart,
    BarChart,
    Tabs,
    MoneyInput,
    DurationInput,
    Skeleton,
    ConfirmDialog,
    InvestmentFormDialog,
    MovementDialog,
    ValuationDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './investment-detail-page.html',
  styleUrl: './investment-detail-page.scss',
})
export class InvestmentDetailPage {
  private readonly investments = inject(InvestmentService);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly profiles = inject(FinancialProfileService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private readonly projectionReload$ = new Subject<void>();

  protected readonly StatTone = StatTone;
  protected readonly MovementKind = MovementKind;
  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;
  protected readonly resultTextClass = resultTextClass;

  protected readonly investmentId = toSignal(this.route.paramMap.pipe(map((params) => params.get('id') ?? '')), {
    initialValue: '',
  });

  protected readonly investment = signal<InvestmentDetail | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly notFound = signal(false);

  protected readonly activeTab = signal('overview');
  protected readonly tabItems: TabItem[] = [
    { id: 'overview', labelKey: 'investments.tabs.overview' },
    { id: 'movements', labelKey: 'investments.tabs.movements' },
    { id: 'valuations', labelKey: 'investments.tabs.valuations' },
    { id: 'projection', labelKey: 'investments.tabs.projection' },
  ];

  protected readonly kindFilter = signal('');
  protected readonly movementPage = signal(1);
  protected readonly movementPageSize = 10;
  protected readonly movements = signal<InvestmentMovement[]>([]);
  protected readonly movementTotal = signal(0);
  protected readonly movementsLoading = signal(true);
  protected readonly movementsError = signal(false);

  protected readonly valuationPage = signal(1);
  protected readonly valuationPageSize = 10;
  protected readonly valuations = signal<InvestmentValuation[]>([]);
  protected readonly valuationTotal = signal(0);
  protected readonly valuationsLoading = signal(true);
  protected readonly valuationsError = signal(false);

  protected readonly projectionContribution = signal<number | null>(null);
  protected readonly projectionRate = signal<number | null>(null);
  protected readonly projectionHorizon = signal<number | null>(DEFAULT_HORIZON);
  private projectionSeeded = false;
  private readonly seedProjection = effect(() => {
    if (!this.profiles.loaded() || this.projectionSeeded) return;
    this.projectionSeeded = true;
    this.projectionHorizon.set(this.profiles.horizonMonths());
    const rate = this.profiles.annualRate();
    if (rate !== null) this.projectionRate.set(rate);
  });
  protected readonly projection = signal<InvestmentProjection | null>(null);
  protected readonly projectionLoading = signal(false);
  protected readonly projectionError = signal(false);

  protected readonly formOpen = signal(false);
  protected readonly movementOpen = signal(false);
  protected readonly editingMovement = signal<InvestmentMovement | null>(null);
  protected readonly valuationOpen = signal(false);
  protected readonly editingValuation = signal<InvestmentValuation | null>(null);
  protected readonly deleteInvestmentOpen = signal(false);
  protected readonly deletingMovement = signal<InvestmentMovement | null>(null);
  protected readonly deletingValuation = signal<InvestmentValuation | null>(null);

  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.InvestmentsUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.InvestmentsDelete));
  protected readonly canEditData = computed(() => this.canUpdate() && this.investment()?.isArchived === false);
  protected readonly movementPages = computed(() => Math.max(1, Math.ceil(this.movementTotal() / this.movementPageSize)));
  protected readonly valuationPages = computed(() => Math.max(1, Math.ceil(this.valuationTotal() / this.valuationPageSize)));

  protected readonly kindOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('investments.allKinds') },
    { value: MovementKind.Contribution, label: this.translate.instant('investments.kind.Contribution') },
    { value: MovementKind.Withdrawal, label: this.translate.instant('investments.kind.Withdrawal') },
  ]);

  protected readonly resultCardTone = computed(() => resultTone(this.investment()?.result));
  protected readonly resultHint = computed(() => formatPercent(this.investment()?.returnPercent, this.language.current(), true));

  protected readonly chartLabels = computed(() =>
    (this.investment()?.series ?? []).map((point) => competenceLabel(point.year, point.month, this.language.current())),
  );

  protected readonly chartDatasets = computed<LineChartDataset[]>(() => {
    const item = this.investment();
    if (!item) return [];
    return [
      {
        label: this.translate.instant('investments.chart.currentValue'),
        data: item.series.map((point) => point.currentValue),
        color: categoryColorClasses(item.colorKey).chart,
      },
      {
        label: this.translate.instant('investments.chart.netInvested'),
        data: item.series.map((point) => point.netInvested),
        color: '#94a3b8',
        borderDash: [6, 4],
      },
    ];
  });

  protected readonly returnLabels = computed(() =>
    (this.investment()?.monthlyReturns ?? []).map((point) =>
      competenceLabel(point.year, point.month, this.language.current()),
    ),
  );

  protected readonly returnDatasets = computed<BarChartDataset[]>(() => [
    {
      label: this.translate.instant('investments.returns.title'),
      data: (this.investment()?.monthlyReturns ?? []).map((point) => point.returnPercent),
      color: '#8b5cf6',
    },
  ]);

  protected readonly projectionLabels = computed(() =>
    (this.projection()?.series ?? []).map((point) => competenceLabel(point.year, point.month, this.language.current())),
  );

  protected readonly projectionDatasets = computed<LineChartDataset[]>(() => {
    const series = this.projection()?.series ?? [];
    if (series.length === 0) return [];
    return [
      {
        label: this.translate.instant('investments.projection.scenarios.conservative'),
        data: series.map((point) => point.conservative),
        color: '#94a3b8',
        borderDash: [6, 4],
      },
      {
        label: this.translate.instant('investments.projection.scenarios.base'),
        data: series.map((point) => point.base),
        color: '#0ea5e9',
      },
      {
        label: this.translate.instant('investments.projection.scenarios.optimistic'),
        data: series.map((point) => point.optimistic),
        color: '#22c55e',
        borderDash: [4, 4],
      },
    ];
  });

  protected readonly canProject = computed(() => {
    const rate = this.projectionRate();
    const horizon = this.projectionHorizon();
    return rate !== null && rate >= 0 && horizon !== null && horizon > 0;
  });

  protected readonly yFormatter = (value: number): string => this.privacy.mask(value);
  protected readonly percentFormatter = (value: number): string => `${value.toFixed(1)}%`;

  private readonly movementsQuery = computed(() => ({
    kind: (this.kindFilter() || null) as MovementKind | null,
    page: this.movementPage(),
    pageSize: this.movementPageSize,
  }));

  private readonly valuationsQuery = computed(() => ({
    page: this.valuationPage(),
    pageSize: this.valuationPageSize,
  }));

  private readonly projectionQuery = computed(() => ({
    investmentId: this.investmentId() || null,
    monthlyContribution: this.projectionContribution(),
    annualRatePercent: this.projectionRate(),
    horizonMonths: this.projectionHorizon(),
  }));

  constructor() {
    merge(toObservable(this.investmentId), this.reload$, this.investments.changed$)
      .pipe(
        debounceTime(100),
        tap(() => this.error.set(false)),
        switchMap(() => {
          const id = this.investmentId();
          if (!id) return of(null);
          return this.investments.get(id).pipe(
            tap((item) => {
              this.investment.set(item);
              this.loading.set(false);
              this.notFound.set(false);
              if (this.projectionContribution() === null && item.plannedThisMonth > 0) {
                this.projectionContribution.set(item.plannedThisMonth);
              }
            }),
            catchError((failure: unknown) => {
              this.investment.set(null);
              this.loading.set(false);
              this.notFound.set(failure instanceof HttpErrorResponse && failure.status === 404);
              this.error.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(
      toObservable(this.movementsQuery),
      toObservable(this.investmentId),
      this.reload$,
      this.investments.changed$,
    )
      .pipe(
        debounceTime(100),
        tap(() => {
          this.movementsLoading.set(true);
          this.movementsError.set(false);
        }),
        switchMap(() => {
          const id = this.investmentId();
          if (!id) return of(null);
          return this.investments.listMovements(id, this.movementsQuery()).pipe(
            tap((result) => {
              this.movements.set(result.items);
              this.movementTotal.set(result.totalCount);
              this.movementsLoading.set(false);
            }),
            catchError(() => {
              this.movements.set([]);
              this.movementTotal.set(0);
              this.movementsLoading.set(false);
              this.movementsError.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(
      toObservable(this.valuationsQuery),
      toObservable(this.investmentId),
      this.reload$,
      this.investments.changed$,
    )
      .pipe(
        debounceTime(100),
        tap(() => {
          this.valuationsLoading.set(true);
          this.valuationsError.set(false);
        }),
        switchMap(() => {
          const id = this.investmentId();
          if (!id) return of(null);
          return this.investments.listValuations(id, this.valuationsQuery()).pipe(
            tap((result) => {
              this.valuations.set(result.items);
              this.valuationTotal.set(result.totalCount);
              this.valuationsLoading.set(false);
            }),
            catchError(() => {
              this.valuations.set([]);
              this.valuationTotal.set(0);
              this.valuationsLoading.set(false);
              this.valuationsError.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.projectionQuery), this.projectionReload$)
      .pipe(
        debounceTime(250),
        switchMap(() => {
          const query = this.projectionQuery();
          if (
            !query.investmentId ||
            query.annualRatePercent === null ||
            query.annualRatePercent < 0 ||
            query.horizonMonths === null ||
            query.horizonMonths <= 0
          ) {
            this.projection.set(null);
            this.projectionLoading.set(false);
            this.projectionError.set(false);
            return of(null);
          }
          this.projectionLoading.set(true);
          this.projectionError.set(false);
          return this.investments
            .projection({
              investmentId: query.investmentId,
              monthlyContribution: query.monthlyContribution ?? 0,
              annualRatePercent: query.annualRatePercent,
              horizonMonths: query.horizonMonths,
            })
            .pipe(
              tap((result) => {
                this.projection.set(result);
                this.projectionLoading.set(false);
              }),
              catchError(() => {
                this.projection.set(null);
                this.projectionLoading.set(false);
                this.projectionError.set(true);
                return of(null);
              }),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  protected money(value: number): string {
    return this.privacy.mask(value);
  }

  protected percent(value: number | null | undefined): string {
    return formatPercent(value, this.language.current(), true);
  }

  protected competence(year: number, month: number): string {
    return competenceLabel(year, month, this.language.current());
  }

  protected valuationVariation(index: number): string | null {
    const items = this.valuations();
    const current = items[index];
    const previous = items[index + 1];
    if (!current || !previous || previous.marketValue === 0) return null;
    const change = ((current.marketValue - previous.marketValue) / previous.marketValue) * 100;
    return formatPercent(change, this.language.current(), true);
  }

  protected scenarioCards = computed(() => {
    const projection = this.projection();
    if (!projection) return [];
    return projection.scenarios.map((scenario) => ({
      ...scenario,
      title: this.translate.instant(`investments.projection.scenarios.${scenario.key}`),
      rateLabel: formatPercent(scenario.annualRatePercent, this.language.current()),
    }));
  });

  protected onKindFilter(value: string): void {
    this.kindFilter.set(value);
    this.movementPage.set(1);
  }

  protected previousMovements(): void {
    if (this.movementPage() <= 1) return;
    this.movementPage.update((page) => page - 1);
  }

  protected nextMovements(): void {
    if (this.movementPage() >= this.movementPages()) return;
    this.movementPage.update((page) => page + 1);
  }

  protected previousValuations(): void {
    if (this.valuationPage() <= 1) return;
    this.valuationPage.update((page) => page - 1);
  }

  protected nextValuations(): void {
    if (this.valuationPage() >= this.valuationPages()) return;
    this.valuationPage.update((page) => page + 1);
  }

  protected openMovement(): void {
    this.editingMovement.set(null);
    this.movementOpen.set(true);
  }

  protected openEditMovement(movement: InvestmentMovement): void {
    this.editingMovement.set(movement);
    this.movementOpen.set(true);
  }

  protected closeMovement(): void {
    this.movementOpen.set(false);
    this.editingMovement.set(null);
  }

  protected openValuation(): void {
    this.editingValuation.set(null);
    this.valuationOpen.set(true);
  }

  protected openEditValuation(valuation: InvestmentValuation): void {
    this.editingValuation.set(valuation);
    this.valuationOpen.set(true);
  }

  protected closeValuation(): void {
    this.valuationOpen.set(false);
    this.editingValuation.set(null);
  }

  protected askDeleteMovement(movement: InvestmentMovement): void {
    this.deletingMovement.set(movement);
  }

  protected cancelDeleteMovement(): void {
    this.deletingMovement.set(null);
  }

  protected confirmDeleteMovement(): void {
    const movement = this.deletingMovement();
    const item = this.investment();
    if (!movement || !item) return;
    this.investments
      .deleteMovement(item.id, movement.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDeleteMovement();
          this.toastr.success(this.translate.instant('toast.movementDeleted'));
        },
        error: () => this.cancelDeleteMovement(),
      });
  }

  protected askDeleteValuation(valuation: InvestmentValuation): void {
    this.deletingValuation.set(valuation);
  }

  protected cancelDeleteValuation(): void {
    this.deletingValuation.set(null);
  }

  protected confirmDeleteValuation(): void {
    const valuation = this.deletingValuation();
    const item = this.investment();
    if (!valuation || !item) return;
    this.investments
      .deleteValuation(item.id, valuation.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDeleteValuation();
          this.toastr.success(this.translate.instant('toast.valuationDeleted'));
        },
        error: () => this.cancelDeleteValuation(),
      });
  }

  protected toggleArchive(): void {
    const item = this.investment();
    if (!item) return;
    this.investments
      .setArchived(item.id, !item.isArchived)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () =>
          this.toastr.success(
            this.translate.instant(item.isArchived ? 'toast.investmentUnarchived' : 'toast.investmentArchived'),
          ),
      });
  }

  protected askDeleteInvestment(): void {
    this.deleteInvestmentOpen.set(true);
  }

  protected cancelDeleteInvestment(): void {
    this.deleteInvestmentOpen.set(false);
  }

  protected confirmDeleteInvestment(): void {
    const item = this.investment();
    if (!item) return;
    this.investments
      .delete(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.deleteInvestmentOpen.set(false);
          this.toastr.success(this.translate.instant('toast.investmentDeleted'));
          if (result.unlinkedAllocationLines > 0) {
            this.toastr.info(
              this.translate.instant('toast.investmentUnlinked', { count: result.unlinkedAllocationLines }),
            );
          }
          void this.router.navigate(['/investments']);
        },
        error: () => this.deleteInvestmentOpen.set(false),
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  protected retryProjection(): void {
    this.projectionReload$.next();
  }
}
