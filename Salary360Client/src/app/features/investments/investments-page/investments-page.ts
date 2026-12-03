import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, catchError, debounceTime, merge, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { DoughnutChart } from '../../../shared/doughnut-chart';
import { Icon } from '../../../shared/icon';
import { LineChart } from '../../../shared/line-chart/line-chart';
import { LineChartDataset } from '../../../shared/line-chart/interfaces/line-chart-dataset.interface';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { categoryColorClasses } from '../../../shared/utils/category-color-classes';
import { categoryIconName } from '../../../shared/utils/category-icon-name';
import { competenceLabel } from '../../../shared/utils/competence-label';
import { InvestmentFormDialog } from '../investment-form-dialog/investment-form-dialog';
import { InvestmentClass } from '../../../core/investments/enums/investment-class.enum';
import { InvestmentListStatus } from '../../../core/investments/enums/investment-list-status.enum';
import { InvestmentType } from '../../../core/investments/enums/investment-type.enum';
import { InvestmentListItem } from '../../../core/investments/interfaces/investment-list-item.interface';
import { PortfolioInsight } from '../../../core/investments/interfaces/portfolio-insight.interface';
import { PortfolioOverview } from '../../../core/investments/interfaces/portfolio-overview.interface';
import { PortfolioSeriesPoint } from '../../../core/investments/interfaces/portfolio-series-point.interface';
import { MovementDialog } from '../movement-dialog/movement-dialog';
import { InvestmentService } from '../../../core/investments/investment.service';
import { compositionColor } from '../utils/composition-colors';
import { formatPercent } from '../utils/percent-format';
import { resultTextClass, resultTone } from '../utils/result-tone';
import { trailingSeriesRange } from '../utils/series-range';
import { ValuationDialog } from '../valuation-dialog/valuation-dialog';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

type CompositionMode = 'class' | 'type';

const SERIES_MONTHS = 12;

@Component({
  selector: 'app-investments-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    SegmentedControl,
    StatCard,
    DoughnutChart,
    LineChart,
    Skeleton,
    ConfirmDialog,
    InvestmentFormDialog,
    MovementDialog,
    ValuationDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './investments-page.html',
  styleUrl: './investments-page.scss',
})
export class InvestmentsPage {
  private readonly investments = inject(InvestmentService);
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();

  protected readonly StatTone = StatTone;
  protected readonly InvestmentListStatus = InvestmentListStatus;
  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;
  protected readonly resultTextClass = resultTextClass;

  protected readonly status = signal<InvestmentListStatus>(InvestmentListStatus.Active);
  protected readonly typeFilter = signal('');
  protected readonly classFilter = signal('');
  protected readonly compositionMode = signal<CompositionMode>('class');
  protected readonly page = signal(1);
  protected readonly pageSize = 12;

  protected readonly items = signal<InvestmentListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly listLoading = signal(true);
  protected readonly listError = signal(false);
  protected readonly overview = signal<PortfolioOverview | null>(null);
  protected readonly overviewLoading = signal(true);
  protected readonly overviewError = signal(false);
  protected readonly series = signal<PortfolioSeriesPoint[]>([]);
  protected readonly seriesLoading = signal(true);
  protected readonly seriesError = signal(false);

  protected readonly formOpen = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly movementOpen = signal(false);
  protected readonly movementInvestment = signal<InvestmentListItem | null>(null);
  protected readonly movementPending = signal<number | null>(null);
  protected readonly valuationOpen = signal(false);
  protected readonly valuationInvestment = signal<InvestmentListItem | null>(null);
  protected readonly deleting = signal<InvestmentListItem | null>(null);

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.InvestmentsCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.InvestmentsUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.InvestmentsDelete));
  protected readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  protected readonly statusOptions: SegmentedOption[] = [
    { value: InvestmentListStatus.Active, labelKey: 'investments.status.Active' },
    { value: InvestmentListStatus.Archived, labelKey: 'investments.status.Archived' },
  ];

  protected readonly compositionOptions: SegmentedOption[] = [
    { value: 'class', labelKey: 'investments.composition.byClass' },
    { value: 'type', labelKey: 'investments.composition.byType' },
  ];

  protected readonly typeOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('investments.allTypes') },
    ...Object.values(InvestmentType).map((type) => ({
      value: type,
      label: this.translate.instant(`investments.type.${type}`),
    })),
  ]);

  protected readonly classOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('investments.allClasses') },
    ...Object.values(InvestmentClass).map((item) => ({
      value: item,
      label: this.translate.instant(`investments.class.${item}`),
    })),
  ]);

  protected readonly compositionSlices = computed(() => {
    const overview = this.overview();
    if (!overview) return [];
    return this.compositionMode() === 'class' ? overview.byClass : overview.byType;
  });

  protected readonly doughnutLabels = computed(() =>
    this.compositionSlices().map((slice) => {
      const prefix = this.compositionMode() === 'class' ? 'investments.class.' : 'investments.type.';
      return this.translate.instant(`${prefix}${slice.key}`);
    }),
  );

  protected readonly doughnutValues = computed(() => this.compositionSlices().map((slice) => slice.value));

  protected readonly doughnutColors = computed(() => this.compositionSlices().map((slice) => compositionColor(slice.key)));

  protected readonly chartLabels = computed(() =>
    this.series().map((point) => competenceLabel(point.year, point.month, this.language.current())),
  );

  protected readonly chartDatasets = computed<LineChartDataset[]>(() => [
    {
      label: this.translate.instant('investments.chart.currentValue'),
      data: this.series().map((point) => point.currentValue),
      color: '#0ea5e9',
    },
    {
      label: this.translate.instant('investments.chart.netInvested'),
      data: this.series().map((point) => point.netInvested),
      color: '#94a3b8',
      borderDash: [6, 4],
    },
  ]);

  protected readonly yFormatter = (value: number): string => this.privacy.mask(value);

  protected readonly showEstimatedWarning = computed(() => this.overview()?.isEstimatedFromCost === true);

  protected readonly showInflationUnavailable = computed(() => {
    const overview = this.overview();
    return overview !== null && overview.inflationAvailable === false;
  });

  protected readonly insights = computed(() => (this.overview()?.insights ?? []).slice(0, 6));

  protected readonly investedDisplay = computed(() => this.moneyOrDash(this.overview()?.totalNetInvested));
  protected readonly currentDisplay = computed(() => this.moneyOrDash(this.overview()?.totalCurrentValue));
  protected readonly resultDisplay = computed(() => this.moneyOrDash(this.overview()?.totalResult));
  protected readonly resultHint = computed(() => {
    const overview = this.overview();
    const nominal = formatPercent(overview?.returnPercent, this.language.current(), true);
    if (!overview?.inflationAvailable || overview.realReturnPercent === null || overview.realReturnPercent === undefined) {
      return nominal;
    }
    const real = formatPercent(overview.realReturnPercent, this.language.current(), true);
    return this.translate.instant('investments.stats.realReturn', { nominal, real });
  });
  protected readonly resultCardTone = computed(() => resultTone(this.overview()?.totalResult));
  protected readonly contributedDisplay = computed(() => this.moneyOrDash(this.overview()?.contributedThisMonth));
  protected readonly contributionProgress = computed(() => {
    const overview = this.overview();
    if (!overview) return null;
    const planned = overview.plannedThisMonth;
    if (planned <= 0) return overview.contributedThisMonth > 0 ? 100 : 0;
    return Math.min(100, (overview.contributedThisMonth / planned) * 100);
  });
  protected readonly contributedHint = computed(() => {
    const planned = this.overview()?.plannedThisMonth;
    if (planned === null || planned === undefined) return '';
    return this.translate.instant('investments.stats.plannedHint', { amount: this.money(planned) });
  });

  private readonly listQuery = computed(() => ({
    status: this.status(),
    type: (this.typeFilter() || null) as InvestmentType | null,
    class: (this.classFilter() || null) as InvestmentClass | null,
    page: this.page(),
    pageSize: this.pageSize,
  }));

  constructor() {
    const changes$ = merge(this.reload$, this.investments.changed$);

    merge(of(undefined), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.overviewLoading.set(true);
          this.overviewError.set(false);
          this.seriesLoading.set(true);
          this.seriesError.set(false);
        }),
        switchMap(() =>
          this.investments.overview().pipe(
            tap((data) => {
              this.overview.set(data);
              this.overviewLoading.set(false);
            }),
            catchError(() => {
              this.overview.set(null);
              this.overviewLoading.set(false);
              this.overviewError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(of(undefined), changes$)
      .pipe(
        debounceTime(200),
        switchMap(() =>
          this.investments.series(trailingSeriesRange(SERIES_MONTHS)).pipe(
            tap((data) => {
              this.series.set(data);
              this.seriesLoading.set(false);
            }),
            catchError(() => {
              this.series.set([]);
              this.seriesLoading.set(false);
              this.seriesError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.listQuery), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(() =>
          this.investments.list(this.listQuery()).pipe(
            tap((result) => {
              this.items.set(result.items);
              this.totalCount.set(result.totalCount);
              this.listLoading.set(false);
            }),
            catchError(() => {
              this.items.set([]);
              this.totalCount.set(0);
              this.listLoading.set(false);
              this.listError.set(true);
              return of(null);
            }),
          ),
        ),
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

  protected insightParams(insight: PortfolioInsight): Record<string, unknown> {
    const mapped: Record<string, unknown> = { ...insight.params };
    for (const [key, value] of Object.entries(insight.params)) {
      if (typeof value === 'number' && (key === 'planned' || key === 'contributed' || key === 'difference')) {
        mapped[key] = this.privacy.mask(value);
      }
      if (typeof value === 'number' && (key === 'percent' || key === 'sharePercent')) {
        mapped[key] = Number(value).toFixed(1);
      }
      if (key === 'class' && typeof value === 'string') {
        mapped[key] = this.translate.instant(`investments.class.${value}`);
      }
    }
    return mapped;
  }

  protected onStatusChange(value: string): void {
    this.status.set(value as InvestmentListStatus);
    this.page.set(1);
  }

  protected onTypeFilter(value: string): void {
    this.typeFilter.set(value);
    this.page.set(1);
  }

  protected onClassFilter(value: string): void {
    this.classFilter.set(value);
    this.page.set(1);
  }

  protected onCompositionMode(value: string): void {
    this.compositionMode.set(value as CompositionMode);
  }

  protected previousPage(): void {
    if (this.page() <= 1) return;
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    if (this.page() >= this.totalPages()) return;
    this.page.update((page) => page + 1);
  }

  protected openCreate(): void {
    this.editingId.set(null);
    this.formOpen.set(true);
  }

  protected openEdit(item: InvestmentListItem): void {
    this.editingId.set(item.id);
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingId.set(null);
  }

  protected openMovement(item: InvestmentListItem, pending: number | null = null): void {
    this.movementInvestment.set(item);
    this.movementPending.set(pending);
    this.movementOpen.set(true);
  }

  protected closeMovement(): void {
    this.movementOpen.set(false);
    this.movementInvestment.set(null);
    this.movementPending.set(null);
  }

  protected openValuation(item: InvestmentListItem): void {
    this.valuationInvestment.set(item);
    this.valuationOpen.set(true);
  }

  protected closeValuation(): void {
    this.valuationOpen.set(false);
    this.valuationInvestment.set(null);
  }

  protected toggleArchive(item: InvestmentListItem): void {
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

  protected askDelete(item: InvestmentListItem): void {
    this.deleting.set(item);
  }

  protected cancelDelete(): void {
    this.deleting.set(null);
  }

  protected confirmDelete(): void {
    const item = this.deleting();
    if (!item) return;
    this.investments
      .delete(item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.cancelDelete();
          this.toastr.success(this.translate.instant('toast.investmentDeleted'));
          if (result.unlinkedAllocationLines > 0) {
            this.toastr.info(
              this.translate.instant('toast.investmentUnlinked', { count: result.unlinkedAllocationLines }),
            );
          }
        },
        error: () => this.cancelDelete(),
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  private moneyOrDash(value: number | null | undefined): string {
    return value === null || value === undefined ? '—' : this.money(value);
  }
}
