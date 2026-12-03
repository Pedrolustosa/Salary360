import { DestroyRef, Injectable, computed, effect, inject, signal, untracked } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Subject, debounceTime } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { DashboardAllocationTotals } from '../interfaces/dashboard-allocation-totals.interface';
import { DashboardAttention } from '../interfaces/dashboard-attention.interface';
import { DashboardAvailability } from '../interfaces/dashboard-availability.interface';
import { DashboardCashFlow } from '../interfaces/dashboard-cash-flow.interface';
import { DashboardExpensesByCategory } from '../interfaces/dashboard-expenses-by-category.interface';
import { DashboardFinancing } from '../interfaces/dashboard-financing.interface';
import { DashboardGoals } from '../interfaces/dashboard-goals.interface';
import { DashboardGoalsOverview } from '../interfaces/dashboard-goals-overview.interface';
import { DashboardInvestments } from '../interfaces/dashboard-investments.interface';
import { DashboardSummary } from '../interfaces/dashboard-summary.interface';
import { DashboardUpcoming } from '../interfaces/dashboard-upcoming.interface';
import { DashboardService } from './dashboard.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';

@Injectable()
export class DashboardPageFacade {
  private readonly api = inject(DashboardService);
  private readonly profiles = inject(FinancialProfileService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private seenCashFlowWindow: number | null = null;

  readonly competence = signal<MonthYearValue>(this.currentCompetence());

  readonly availability = signal<DashboardAvailability | null>(null);
  readonly availabilityLoading = signal(true);
  readonly availabilityError = signal(false);

  readonly summary = signal<DashboardSummary | null>(null);
  readonly summaryLoading = signal(true);
  readonly summaryError = signal(false);

  readonly allocationTotals = signal<DashboardAllocationTotals | null>(null);
  readonly allocationLoading = signal(false);
  readonly allocationError = signal(false);

  readonly cashFlow = signal<DashboardCashFlow | null>(null);
  readonly cashFlowLoading = signal(false);
  readonly cashFlowError = signal(false);

  readonly categories = signal<DashboardExpensesByCategory | null>(null);
  readonly categoriesLoading = signal(false);
  readonly categoriesError = signal(false);

  readonly goals = signal<DashboardGoals | null>(null);
  readonly goalsLoading = signal(false);
  readonly goalsError = signal(false);

  readonly financing = signal<DashboardFinancing | null>(null);
  readonly financingLoading = signal(false);
  readonly financingError = signal(false);

  readonly investments = signal<DashboardInvestments | null>(null);
  readonly investmentsLoading = signal(false);
  readonly investmentsError = signal(false);

  readonly upcoming = signal<DashboardUpcoming | null>(null);
  readonly upcomingLoading = signal(false);
  readonly upcomingError = signal(false);

  readonly attention = signal<DashboardAttention | null>(null);
  readonly attentionLoading = signal(true);
  readonly attentionError = signal(false);

  readonly goalsOverview = signal<DashboardGoalsOverview | null>(null);
  readonly goalsOverviewLoading = signal(false);
  readonly goalsOverviewError = signal(false);

  readonly showGettingStarted = computed(() => {
    const availability = this.availability();
    return availability !== null && !availability.hasSalary;
  });

  readonly canViewSalaries = computed(() => this.auth.hasPermission(Permission.SalariesView));
  readonly canViewExpenses = computed(() => this.auth.hasPermission(Permission.ExpensesView));
  readonly canViewAllocations = computed(() => this.auth.hasPermission(Permission.AllocationsView));
  readonly canViewGoals = computed(() => this.auth.hasPermission(Permission.GoalsView));
  readonly canViewFinancing = computed(() => this.auth.hasPermission(Permission.FinancingView));
  readonly canViewInvestments = computed(() => this.auth.hasPermission(Permission.InvestmentsView));
  readonly canViewUsers = computed(() => this.auth.hasPermission(Permission.UsersView));

  constructor() {
    toObservable(this.competence)
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.reload());
    this.reload$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.loadAll());
    this.loadAll();
    effect(() => {
      const months = this.profiles.dashboardMonths();
      if (this.seenCashFlowWindow === null) {
        this.seenCashFlowWindow = months;
        return;
      }
      if (this.seenCashFlowWindow === months || !this.canViewSalaries()) return;
      this.seenCashFlowWindow = months;
      const { year, month } = untracked(() => this.competence());
      this.loadCashFlow(year, month);
    });
  }

  reload(): void {
    this.reload$.next();
  }

  setCompetence(value: MonthYearValue): void {
    this.competence.set(value);
  }

  private loadAll(): void {
    const { year, month } = this.competence();
    this.loadAvailability(year, month);
    if (this.canViewSalaries()) {
      this.loadSummary(year, month);
      this.loadCashFlow(year, month);
    } else {
      this.summaryLoading.set(false);
      this.cashFlowLoading.set(false);
    }
    if (this.canViewAllocations()) {
      this.loadAllocation(year, month);
    } else {
      this.allocationLoading.set(false);
    }
    if (this.canViewExpenses()) {
      this.loadCategories(year, month);
      this.loadUpcoming();
    } else {
      this.categoriesLoading.set(false);
      this.upcomingLoading.set(false);
    }
    if (this.canViewGoals()) {
      this.loadGoals();
      this.loadGoalsOverview();
    } else {
      this.goalsLoading.set(false);
      this.goalsOverviewLoading.set(false);
    }
    if (this.canViewFinancing()) {
      this.loadFinancing(year, month);
    } else {
      this.financingLoading.set(false);
    }
    if (this.canViewInvestments()) {
      this.loadInvestments();
    } else {
      this.investmentsLoading.set(false);
    }
    this.loadAttention(year, month);
  }

  private loadAvailability(year: number, month: number): void {
    this.availabilityLoading.set(true);
    this.availabilityError.set(false);
    this.api.availability(year, month).subscribe({
      next: (value) => {
        this.availability.set(value);
        this.availabilityLoading.set(false);
      },
      error: () => {
        this.availabilityError.set(true);
        this.availabilityLoading.set(false);
      },
    });
  }

  private loadSummary(year: number, month: number): void {
    this.summaryLoading.set(true);
    this.summaryError.set(false);
    this.api.summary(year, month).subscribe({
      next: (value) => {
        this.summary.set(value);
        this.summaryLoading.set(false);
      },
      error: () => {
        this.summaryError.set(true);
        this.summaryLoading.set(false);
      },
    });
  }

  private loadAllocation(year: number, month: number): void {
    this.allocationLoading.set(true);
    this.allocationError.set(false);
    this.api.allocationTotals(year, month).subscribe({
      next: (value) => {
        this.allocationTotals.set(value);
        this.allocationLoading.set(false);
      },
      error: () => {
        this.allocationError.set(true);
        this.allocationLoading.set(false);
      },
    });
  }

  private loadCashFlow(endYear: number, endMonth: number): void {
    this.cashFlowLoading.set(true);
    this.cashFlowError.set(false);
    this.api.cashFlow(endYear, endMonth, this.profiles.dashboardMonths()).subscribe({
      next: (value) => {
        this.cashFlow.set(value);
        this.cashFlowLoading.set(false);
      },
      error: () => {
        this.cashFlowError.set(true);
        this.cashFlowLoading.set(false);
      },
    });
  }

  private loadCategories(year: number, month: number): void {
    this.categoriesLoading.set(true);
    this.categoriesError.set(false);
    this.api.expensesByCategory(year, month, 5).subscribe({
      next: (value) => {
        this.categories.set(value);
        this.categoriesLoading.set(false);
      },
      error: () => {
        this.categoriesError.set(true);
        this.categoriesLoading.set(false);
      },
    });
  }

  private loadGoals(): void {
    this.goalsLoading.set(true);
    this.goalsError.set(false);
    this.api.goals(3).subscribe({
      next: (value) => {
        this.goals.set(value);
        this.goalsLoading.set(false);
      },
      error: () => {
        this.goalsError.set(true);
        this.goalsLoading.set(false);
      },
    });
  }

  private loadFinancing(_year: number, _month: number): void {
    this.financingLoading.set(true);
    this.financingError.set(false);
    this.api.financing().subscribe({
      next: (value) => {
        this.financing.set(value);
        this.financingLoading.set(false);
      },
      error: () => {
        this.financingError.set(true);
        this.financingLoading.set(false);
      },
    });
  }

  private loadInvestments(): void {
    this.investmentsLoading.set(true);
    this.investmentsError.set(false);
    this.api.investments().subscribe({
      next: (value) => {
        this.investments.set(value);
        this.investmentsLoading.set(false);
      },
      error: () => {
        this.investmentsError.set(true);
        this.investmentsLoading.set(false);
      },
    });
  }

  private loadUpcoming(): void {
    this.upcomingLoading.set(true);
    this.upcomingError.set(false);
    this.api.upcoming(15).subscribe({
      next: (value) => {
        this.upcoming.set(value);
        this.upcomingLoading.set(false);
      },
      error: () => {
        this.upcomingError.set(true);
        this.upcomingLoading.set(false);
      },
    });
  }

  private loadAttention(year: number, month: number): void {
    this.attentionLoading.set(true);
    this.attentionError.set(false);
    this.api.attention(year, month).subscribe({
      next: (value) => {
        this.attention.set(value);
        this.attentionLoading.set(false);
      },
      error: () => {
        this.attentionError.set(true);
        this.attentionLoading.set(false);
      },
    });
  }

  private loadGoalsOverview(): void {
    this.goalsOverviewLoading.set(true);
    this.goalsOverviewError.set(false);
    this.api.goalsOverview().subscribe({
      next: (value) => {
        this.goalsOverview.set(value);
        this.goalsOverviewLoading.set(false);
      },
      error: () => {
        this.goalsOverviewError.set(true);
        this.goalsOverviewLoading.set(false);
      },
    });
  }

  private currentCompetence(): MonthYearValue {
    const now = new Date();
    return { year: now.getFullYear(), month: now.getMonth() + 1 };
  }
}