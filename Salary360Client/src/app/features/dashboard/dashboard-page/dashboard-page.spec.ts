import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { ActivatedRoute, Router, convertToParamMap } from '@angular/router';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { BehaviorSubject, of } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';
import { AllocationSituation } from '../enums/allocation-situation.enum';
import { DashboardTab } from '../enums/dashboard-tab.enum';
import { DashboardService } from '../services/dashboard.service';
import { DashboardPage } from './dashboard-page';

describe('DashboardPage', () => {
  let fixture: ComponentFixture<DashboardPage>;
  let router: Router;

  const queryMap$ = new BehaviorSubject(convertToParamMap({ tab: 'month', year: '2026', month: '11' }));
  const route = { snapshot: { queryParamMap: convertToParamMap({ tab: 'month', year: '2026', month: '11' }) }, queryParamMap: queryMap$.asObservable() };

  const availabilityWithSalary = {
    canViewSalaries: true,
    canViewExpenses: true,
    canViewAllocations: true,
    canViewGoals: true,
    canViewFinancing: true,
    canViewInvestments: true,
    hasSalary: true,
  };

  const availabilityWithoutSalary = { ...availabilityWithSalary, hasSalary: false };

  const summary = {
    year: 2026,
    month: 11,
    hasSalary: true,
    netAmount: 5000,
    expensesTotal: 1000,
    committedPercent: 20,
    plannedSavings: 200,
    freeAmount: 3800,
    allocationSituation: AllocationSituation.Balanced,
    hasAllocation: true,
    investedCurrentValue: null,
    portfolioResult: null,
    outstandingBalance: null,
    monthInstallmentsTotal: 0,
  };

  const api = {
    availability: vi.fn(),
    summary: vi.fn(),
    cashFlow: vi.fn(),
    expensesByCategory: vi.fn(),
    goals: vi.fn(),
    financing: vi.fn(),
    investments: vi.fn(),
    upcoming: vi.fn(),
    attention: vi.fn(),
    allocationTotals: vi.fn(),
    goalsOverview: vi.fn(),
  };

  const auth = { hasPermission: vi.fn((_permission?: Permission) => true) };

  interface PageInternals {
    onTabChange(id: string): void;
    goCurrentMonth(): void;
    facade: { setCompetence(value: { year: number; month: number }): void };
  }

  function page(): PageInternals {
    return fixture.componentInstance as unknown as PageInternals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  function mockApis(hasSalary = true): void {
    api.availability.mockReturnValue(of(hasSalary ? availabilityWithSalary : availabilityWithoutSalary));
    api.summary.mockReturnValue(of(summary));
    api.cashFlow.mockReturnValue(of({ points: [] }));
    api.expensesByCategory.mockReturnValue(of({ slices: [] }));
    api.goals.mockReturnValue(of({ items: [] }));
    api.financing.mockReturnValue(of({ totalOutstandingBalance: 0, monthInstallmentsTotal: 0, percentOfNetSalary: null, plans: [] }));
    api.investments.mockReturnValue(of({ totalCurrentValue: 0, totalNetInvested: 0, totalResult: 0, returnPercent: null, isEstimatedFromCost: false, byClass: [] }));
    api.upcoming.mockReturnValue(of({ items: [] }));
    api.attention.mockReturnValue(of({ items: [] }));
    api.allocationTotals.mockReturnValue(of(null));
    api.goalsOverview.mockReturnValue(of({ totalSaved: 0 }));
  }

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(DashboardPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    auth.hasPermission.mockReturnValue(true);
    mockApis();

    await TestBed.configureTestingModule({
      imports: [DashboardPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: DashboardService, useValue: api },
        { provide: AuthService, useValue: auth },
        {
          provide: FinancialProfileService,
          useValue: {
            loaded: signal(true),
            dashboardMonths: signal(6),
            load: () => of(null),
            indicators: () => of(null),
          },
        },
        { provide: ActivatedRoute, useValue: route },
      ],
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should switch tabs and sync query params', async () => {
    await render();
    page().onTabChange(DashboardTab.Patrimony);
    fixture.detectChanges();
    expect(router.navigate).toHaveBeenCalledWith(
      [],
      expect.objectContaining({
        queryParams: expect.objectContaining({ tab: DashboardTab.Patrimony, year: 2026, month: 11 }),
        replaceUrl: true,
      }),
    );
    expect(root().textContent).toContain('dashboard.netWorth.title');
  });

  it('should debounce competence changes before reloading', async () => {
    await render();
    const initial = api.summary.mock.calls.length;
    page().facade.setCompetence({ year: 2026, month: 10 });
    page().facade.setCompetence({ year: 2026, month: 9 });
    expect(api.summary.mock.calls.length).toBe(initial);
    await vi.advanceTimersByTimeAsync(300);
    expect(api.summary.mock.calls.length).toBeGreaterThan(initial);
  });

  it('should go to the current month', async () => {
    await render();
    const now = new Date();
    page().goCurrentMonth();
    expect(router.navigate).toHaveBeenCalledWith(
      [],
      expect.objectContaining({
        queryParams: expect.objectContaining({ year: now.getFullYear(), month: now.getMonth() + 1 }),
      }),
    );
  });

  it('should gate shortcuts by permission', async () => {
    auth.hasPermission.mockImplementation((permission?: Permission) => permission === Permission.SalariesView);
    await render();
    expect(root().textContent).not.toContain('dashboard.shortcuts.newExpense');
    expect(root().textContent).not.toContain('dashboard.shortcuts.simulateFinancing');
  });

  it('should show administration tab only with Users.View', async () => {
    auth.hasPermission.mockImplementation((permission?: Permission) => permission !== Permission.UsersView);
    await render();
    expect(root().textContent).not.toContain('dashboard.tabs.admin');
    auth.hasPermission.mockReturnValue(true);
    fixture = TestBed.createComponent(DashboardPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.tabs.admin');
  });

  it('should omit salary sections without Salaries.View', async () => {
    auth.hasPermission.mockImplementation((permission?: Permission) => permission !== Permission.SalariesView);
    await render();
    expect(root().querySelector('app-dashboard-kpis')).toBeNull();
    expect(root().querySelector('app-dashboard-cash-flow-card')).toBeNull();
  });

  it('should show getting started when there is no salary', async () => {
    mockApis(false);
    await render();
    expect(root().textContent).toContain('dashboard.gettingStarted.title');
    expect(root().querySelector('app-dashboard-kpis')).toBeNull();
  });

  it('should apply competence from query params', async () => {
    await render();
    api.summary.mockClear();
    queryMap$.next(convertToParamMap({ tab: 'month', year: '2025', month: '3' }));
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    expect(api.summary).toHaveBeenCalledWith(2025, 3);
  });
});