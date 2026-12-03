import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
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
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { BarChart } from '../../../shared/bar-chart/bar-chart';
import { BarChartDataset } from '../../../shared/bar-chart/interfaces/bar-chart-dataset.interface';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { Icon } from '../../../shared/icon';
import { Modal } from '../../../shared/modal/modal';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { ProgressBar } from '../../../shared/progress-bar/progress-bar';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { Tabs } from '../../../shared/tabs/tabs';
import { TabItem } from '../../../shared/tabs/interfaces/tab-item.interface';
import { competenceLabel } from '../../../shared/utils/competence-label';
import { FinancingProposalFormDialog } from '../financing-proposal-form-dialog/financing-proposal-form-dialog';
import { ExtraAmortizationEffect } from '../enums/extra-amortization-effect.enum';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { AmortizationScheduleRow } from '../interfaces/amortization-schedule-row.interface';
import { DownPaymentFunding } from '../interfaces/down-payment-funding.interface';
import { FinancingCostRequest } from '../interfaces/financing-cost-request.interface';
import { FinancingPlanComparison } from '../interfaces/financing-plan-comparison.interface';
import { FinancingPlanDetail } from '../interfaces/financing-plan-detail.interface';
import { FinancingProposalRanking } from '../interfaces/financing-proposal-ranking.interface';
import { FinancingProposalSummary } from '../interfaces/financing-proposal-summary.interface';
import { FinancingStatus } from '../interfaces/financing-status.interface';
import { SyncFinancingExpenses } from '../interfaces/sync-financing-expenses.interface';
import { FinancingService } from '../services/financing.service';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

type LoadState = 'loading' | 'success' | 'error' | 'notFound';
type SortKey = 'cet' | 'totalCost';

@Component({
  selector: 'app-financing-plan-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Tabs,
    Skeleton,
    ProgressBar,
    Select,
    SegmentedControl,
    BarChart,
    Modal,
    MoneyInput,
    MonthYearPicker,
    ConfirmDialog,
    FinancingProposalFormDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financing-plan-page.html',
  styleUrl: './financing-plan-page.scss',
})
export class FinancingPlanPage {
  private readonly financing = inject(FinancingService);
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();

  protected readonly FinancingPlanStatus = FinancingPlanStatus;
  protected readonly ExtraAmortizationEffect = ExtraAmortizationEffect;

  private readonly planId = toSignal(
    this.route.paramMap.pipe(map((params) => params.get('id') ?? '')),
    { initialValue: '' },
  );

  protected readonly plan = signal<FinancingPlanDetail | null>(null);
  protected readonly loadState = signal<LoadState>('loading');
  protected readonly activeTab = signal('proposals');

  protected readonly comparison = signal<FinancingPlanComparison | null>(null);
  protected readonly comparisonLoading = signal(false);
  protected readonly comparisonError = signal(false);
  protected readonly sortKey = signal<SortKey>('cet');
  protected readonly minPercent = signal(0);
  protected readonly maxPercent = signal(40);
  protected readonly stepPercent = signal(5);
  protected readonly funding = signal<DownPaymentFunding | null>(null);

  protected readonly scheduleRows = signal<AmortizationScheduleRow[]>([]);
  protected readonly scheduleTotal = signal(0);
  protected readonly schedulePage = signal(1);
  protected readonly schedulePageSize = 24;
  protected readonly scheduleLoading = signal(false);
  protected readonly scheduleError = signal(false);
  protected readonly yearFilter = signal('');

  protected readonly status = signal<FinancingStatus | null>(null);
  protected readonly statusLoading = signal(false);
  protected readonly statusError = signal(false);
  protected readonly syncResult = signal<SyncFinancingExpenses | null>(null);
  protected readonly syncing = signal(false);

  protected readonly proposalFormOpen = signal(false);
  protected readonly editingProposal = signal<FinancingProposalSummary | null>(null);
  protected readonly deletingProposal = signal<FinancingProposalSummary | null>(null);
  protected readonly contractOpen = signal(false);
  protected readonly contractProposalId = signal('');
  protected readonly contractCompetence = signal<MonthYearValue | null>(null);
  protected readonly contracting = signal(false);
  protected readonly cancelContractOpen = signal(false);
  protected readonly extraOpen = signal(false);
  protected readonly extraAmount = signal<number | null>(null);
  protected readonly extraEffect = signal<ExtraAmortizationEffect>(ExtraAmortizationEffect.ReduceTerm);
  protected readonly extraCompetence = signal<MonthYearValue | null>(null);
  protected readonly savingExtra = signal(false);

  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.FinancingUpdate));
  protected readonly isContracted = computed(
    () => this.plan()?.status === FinancingPlanStatus.Contracted,
  );

  protected readonly tabItems = computed<TabItem[]>(() => {
    const items: TabItem[] = [
      { id: 'proposals', labelKey: 'financing.tabs.proposals' },
      { id: 'comparison', labelKey: 'financing.tabs.comparison' },
      { id: 'schedule', labelKey: 'financing.tabs.schedule' },
    ];
    if (this.isContracted()) {
      items.push({ id: 'tracking', labelKey: 'financing.tabs.tracking' });
    }
    return items;
  });

  protected readonly sortOptions: SegmentedOption[] = [
    { value: 'cet', labelKey: 'financing.comparison.sortCet' },
    { value: 'totalCost', labelKey: 'financing.comparison.sortTotalCost' },
  ];

  protected readonly effectOptions: SegmentedOption[] = [
    { value: ExtraAmortizationEffect.ReduceTerm, labelKey: 'financing.effect.ReduceTerm' },
    {
      value: ExtraAmortizationEffect.ReduceInstallment,
      labelKey: 'financing.effect.ReduceInstallment',
    },
  ];

  protected readonly rankingByProposal = computed(() => {
    const map = new Map<string, FinancingProposalRanking>();
    for (const ranking of this.comparison()?.rankings ?? []) {
      map.set(ranking.proposalId, ranking);
    }
    return map;
  });

  protected readonly sortedRankings = computed(() => {
    const rankings = [...(this.comparison()?.rankings ?? [])];
    const key = this.sortKey();
    rankings.sort((a, b) =>
      key === 'cet' ? a.rankByCet - b.rankByCet : a.rankByTotalCost - b.rankByTotalCost,
    );
    return rankings;
  });

  protected readonly proposalOptions = computed<SelectOption[]>(() =>
    (this.plan()?.proposals ?? []).map((proposal) => ({
      value: proposal.id,
      label: `${proposal.institution} (${this.translate.instant(`financing.system.${proposal.amortizationSystem}`)})`,
    })),
  );

  protected readonly yearOptions = computed<SelectOption[]>(() => {
    const years = new Set<number>();
    for (const row of this.scheduleRows()) {
      if (row.year) years.add(row.year);
    }
    return [
      { value: '', label: this.translate.instant('financing.schedule.allYears') },
      ...[...years].sort().map((year) => ({ value: String(year), label: String(year) })),
    ];
  });

  protected readonly filteredScheduleRows = computed(() => {
    const year = this.yearFilter();
    if (!year) return this.scheduleRows();
    return this.scheduleRows().filter((row) => String(row.year) === year);
  });

  protected readonly scheduleTotalPages = computed(() =>
    Math.max(1, Math.ceil(this.scheduleTotal() / this.schedulePageSize)),
  );

  protected readonly copyCostsFrom = computed<FinancingCostRequest[] | null>(() => {
    const proposals = this.plan()?.proposals ?? [];
    if (!proposals.length || this.editingProposal()) return null;
    const last = proposals[proposals.length - 1];
    return last.costs.map((cost) => ({
      name: cost.name,
      amount: cost.amount,
      financed: cost.financed,
      countsTowardCet: cost.countsTowardCet,
    }));
  });

  protected readonly scenarioLabels = computed(() =>
    (this.comparison()?.downPaymentScenarios ?? []).map(
      (point) => `${point.downPaymentPercent.toFixed(0)}%`,
    ),
  );

  protected readonly scenarioDatasets = computed<BarChartDataset[]>(() => {
    const scenarios = this.comparison()?.downPaymentScenarios ?? [];
    return [
      {
        label: this.translate.instant('financing.form.downPayment'),
        data: scenarios.map((point) => point.downPaymentAmount),
        color: '#059669',
      },
      {
        label: this.translate.instant('financing.results.firstInstallment'),
        data: scenarios.map((point) => point.firstInstallment),
        color: '#6366f1',
      },
      {
        label: this.translate.instant('financing.results.financedAmount'),
        data: scenarios.map((point) => point.financedAmount),
        color: '#f59e0b',
      },
    ];
  });

  protected readonly progressPercent = computed(() => {
    const status = this.status();
    if (!status) return 0;
    const total = status.paidInstallments + status.remainingInstallments;
    if (total <= 0) return 0;
    return Math.round((status.paidInstallments / total) * 100);
  });

  protected readonly currentCompetenceKey = computed(() => {
    const now = new Date();
    return `${now.getFullYear()}-${now.getMonth() + 1}`;
  });

  private readonly comparisonQuery = computed(() => ({
    id: this.planId(),
    minPercent: this.minPercent(),
    maxPercent: this.maxPercent(),
    stepPercent: this.stepPercent(),
    tab: this.activeTab(),
  }));

  private readonly scheduleQuery = computed(() => ({
    id: this.planId(),
    page: this.schedulePage(),
    tab: this.activeTab(),
    proposalId: this.plan()?.contractedProposalId ?? this.plan()?.proposals[0]?.id ?? null,
  }));

  constructor() {
    const changes$ = merge(this.reload$, this.financing.changed$);

    merge(
      toObservable(this.planId).pipe(distinctUntilChanged()),
      changes$,
    )
      .pipe(
        debounceTime(50),
        tap(() => this.loadState.set('loading')),
        switchMap(() => {
          const id = this.planId();
          if (!id) {
            this.loadState.set('notFound');
            return of(null);
          }
          return this.financing.getPlan(id).pipe(
            tap((plan) => {
              this.plan.set(plan);
              this.loadState.set('success');
              if (!this.isContracted() && this.activeTab() === 'tracking') {
                this.activeTab.set('proposals');
              }
            }),
            catchError((error: { status?: number }) => {
              this.plan.set(null);
              this.loadState.set(error?.status === 404 ? 'notFound' : 'error');
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.comparisonQuery), changes$)
      .pipe(
        debounceTime(200),
        switchMap(() => {
          const query = this.comparisonQuery();
          if (query.tab !== 'comparison' && query.tab !== 'proposals') return of(null);
          if (!query.id) return of(null);
          this.comparisonLoading.set(true);
          this.comparisonError.set(false);
          return this.financing
            .comparison(query.id, {
              minPercent: query.minPercent,
              maxPercent: query.maxPercent,
              stepPercent: query.stepPercent,
            })
            .pipe(
              tap((data) => {
                this.comparison.set(data);
                this.comparisonLoading.set(false);
              }),
              catchError(() => {
                this.comparison.set(null);
                this.comparisonLoading.set(false);
                this.comparisonError.set(true);
                return of(null);
              }),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.comparisonQuery), changes$)
      .pipe(
        debounceTime(200),
        switchMap(() => {
          const query = this.comparisonQuery();
          if (query.tab !== 'comparison' || !query.id) return of(null);
          return this.financing.downPaymentFunding(query.id).pipe(
            tap((data) => this.funding.set(data)),
            catchError(() => {
              this.funding.set(null);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.scheduleQuery), changes$)
      .pipe(
        debounceTime(200),
        switchMap(() => {
          const query = this.scheduleQuery();
          if (query.tab !== 'schedule' || !query.id) return of(null);
          this.scheduleLoading.set(true);
          this.scheduleError.set(false);
          return this.financing
            .schedule(query.id, {
              proposalId: query.proposalId,
              page: query.page,
              pageSize: this.schedulePageSize,
            })
            .pipe(
              tap((result) => {
                this.scheduleRows.set(result.items);
                this.scheduleTotal.set(result.total);
                this.scheduleLoading.set(false);
              }),
              catchError(() => {
                this.scheduleRows.set([]);
                this.scheduleTotal.set(0);
                this.scheduleLoading.set(false);
                this.scheduleError.set(true);
                return of(null);
              }),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(
      toObservable(this.activeTab),
      toObservable(this.planId),
      changes$,
    )
      .pipe(
        debounceTime(200),
        switchMap(() => {
          if (this.activeTab() !== 'tracking' || !this.planId() || !this.isContracted()) {
            return of(null);
          }
          this.statusLoading.set(true);
          this.statusError.set(false);
          return this.financing.status(this.planId()).pipe(
            tap((data) => {
              this.status.set(data);
              this.statusLoading.set(false);
            }),
            catchError(() => {
              this.status.set(null);
              this.statusLoading.set(false);
              this.statusError.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  protected money(value: number | null | undefined): string {
    if (value === null || value === undefined) return '—';
    return this.privacy.mask(value);
  }

  protected percent(value: number | null | undefined): string {
    if (value === null || value === undefined || !Number.isFinite(value)) return '—';
    return `${value.toFixed(2)}%`;
  }

  protected competence(year: number | null | undefined, month: number | null | undefined): string {
    if (!year || !month) return '—';
    return competenceLabel(year, month, this.language.current());
  }

  protected insightParams(params: Record<string, unknown>): Record<string, unknown> {
    const mapped: Record<string, unknown> = { ...params };
    for (const [key, value] of Object.entries(params)) {
      if (typeof value === 'number' && (key.includes('amount') || key === 'amount')) {
        mapped[key] = this.privacy.mask(value);
      }
      if (key.includes('difference') && typeof value === 'number') {
        mapped[key] =
          Math.abs(value) >= 100
            ? this.privacy.mask(value)
            : `${value.toFixed(2)}%`;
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

  protected isBestCet(proposalId: string): boolean {
    return this.rankingByProposal().get(proposalId)?.rankByCet === 1;
  }

  protected isBestTotalCost(proposalId: string): boolean {
    return this.rankingByProposal().get(proposalId)?.rankByTotalCost === 1;
  }

  protected isCurrentRow(row: AmortizationScheduleRow): boolean {
    if (!row.year || !row.month) return false;
    return `${row.year}-${row.month}` === this.currentCompetenceKey();
  }

  protected retry(): void {
    this.reload$.next();
  }

  protected openAddProposal(): void {
    this.editingProposal.set(null);
    this.proposalFormOpen.set(true);
  }

  protected openEditProposal(proposal: FinancingProposalSummary): void {
    this.editingProposal.set(proposal);
    this.proposalFormOpen.set(true);
  }

  protected closeProposalForm(): void {
    this.proposalFormOpen.set(false);
    this.editingProposal.set(null);
  }

  protected askDeleteProposal(proposal: FinancingProposalSummary): void {
    this.deletingProposal.set(proposal);
  }

  protected cancelDeleteProposal(): void {
    this.deletingProposal.set(null);
  }

  protected confirmDeleteProposal(): void {
    const proposal = this.deletingProposal();
    const id = this.planId();
    if (!proposal || !id) return;
    this.financing
      .deleteProposal(id, proposal.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDeleteProposal();
          this.toastr.success(this.translate.instant('toast.financingProposalDeleted'));
        },
        error: () => this.cancelDeleteProposal(),
      });
  }

  protected openContract(): void {
    const proposals = this.plan()?.proposals ?? [];
    this.contractProposalId.set(proposals[0]?.id ?? '');
    this.contractCompetence.set(null);
    this.contractOpen.set(true);
  }

  protected closeContract(): void {
    this.contractOpen.set(false);
  }

  protected confirmContract(): void {
    const id = this.planId();
    const proposalId = this.contractProposalId();
    const competence = this.contractCompetence();
    if (!id || !proposalId || !competence) return;
    this.contracting.set(true);
    this.financing
      .contract(id, {
        proposalId,
        firstInstallmentYear: competence.year,
        firstInstallmentMonth: competence.month,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.contracting.set(false);
          this.contractOpen.set(false);
          this.toastr.success(this.translate.instant('toast.financingContracted'));
          this.activeTab.set('tracking');
        },
        error: () => this.contracting.set(false),
      });
  }

  protected askCancelContract(): void {
    this.cancelContractOpen.set(true);
  }

  protected closeCancelContract(): void {
    this.cancelContractOpen.set(false);
  }

  protected confirmCancelContract(): void {
    const id = this.planId();
    if (!id) return;
    this.financing
      .cancelContract(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelContractOpen.set(false);
          this.toastr.success(this.translate.instant('toast.financingContractCancelled'));
          this.activeTab.set('proposals');
        },
        error: () => this.cancelContractOpen.set(false),
      });
  }

  protected openExtra(): void {
    this.extraAmount.set(null);
    this.extraEffect.set(ExtraAmortizationEffect.ReduceTerm);
    this.extraCompetence.set(null);
    this.extraOpen.set(true);
  }

  protected closeExtra(): void {
    this.extraOpen.set(false);
  }

  protected saveExtra(): void {
    const id = this.planId();
    const amount = this.extraAmount();
    const competence = this.extraCompetence();
    if (!id || !amount || amount <= 0 || !competence) return;
    this.savingExtra.set(true);
    this.financing
      .addExtraPayment(id, {
        year: competence.year,
        month: competence.month,
        amount,
        effect: this.extraEffect(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.savingExtra.set(false);
          this.extraOpen.set(false);
          this.toastr.success(this.translate.instant('toast.financingExtraAdded'));
        },
        error: () => this.savingExtra.set(false),
      });
  }

  protected syncExpenses(): void {
    const id = this.planId();
    if (!id) return;
    this.syncing.set(true);
    this.syncResult.set(null);
    this.financing
      .syncExpenses(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.syncing.set(false);
          this.syncResult.set(result);
          this.toastr.success(
            this.translate.instant('financing.tracking.syncResult', {
              created: result.created,
              updated: result.updated,
              ignored: result.ignored,
            }),
          );
        },
        error: () => this.syncing.set(false),
      });
  }

  protected previousSchedulePage(): void {
    if (this.schedulePage() <= 1) return;
    this.schedulePage.update((page) => page - 1);
  }

  protected nextSchedulePage(): void {
    if (this.schedulePage() >= this.scheduleTotalPages()) return;
    this.schedulePage.update((page) => page + 1);
  }

  protected applyScenarioRange(): void {
    const min = this.minPercent();
    const max = this.maxPercent();
    const step = this.stepPercent();
    if (min < 0 || max > 100 || max < min || step <= 0) return;
    this.reload$.next();
  }
}
