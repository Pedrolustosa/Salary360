import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { BehaviorSubject, Subject, of } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { AmortizationSystem } from '../enums/amortization-system.enum';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingService } from '../services/financing.service';
import { FinancingPlanPage } from './financing-plan-page';

describe('FinancingPlanPage', () => {
  let fixture: ComponentFixture<FinancingPlanPage>;
  const financingChanged$ = new Subject<void>();
  const paramMap$ = new BehaviorSubject(convertToParamMap({ id: 'p1' }));

  const proposal = {
    id: 'pr1',
    institution: 'Banco Alpha',
    amortizationSystem: AmortizationSystem.Price,
    rateKind: RateKind.Annual,
    ratePercent: 9.5,
    insurancePercentPerMonth: 0.05,
    monthlyFee: 25,
    notes: null,
    costs: [],
    firstInstallment: 3500,
    cetAnnual: 10.2,
    totalCost: 720000,
  };

  const plan = {
    id: 'p1',
    name: 'Apartamento Centro',
    assetType: 'Property',
    assetValue: 500000,
    downPayment: 100000,
    termMonths: 360,
    downPaymentGoalId: null,
    notes: null,
    status: FinancingPlanStatus.Planning,
    contractedProposalId: null,
    firstInstallmentYear: null,
    firstInstallmentMonth: null,
    proposals: [proposal],
    extraPayments: [],
    createdAtUtc: '2026-01-01T00:00:00Z',
    updatedAtUtc: '2026-01-01T00:00:00Z',
  };

  const comparison = {
    rankings: [
      {
        proposalId: 'pr1',
        institution: 'Banco Alpha',
        amortizationSystem: AmortizationSystem.Price,
        firstInstallment: 3500,
        cetAnnual: 10.2,
        totalCost: 720000,
        rankByCet: 1,
        rankByTotalCost: 1,
      },
    ],
    cetDifferenceBestVsWorst: 0,
    totalCostDifferenceBestVsWorst: 0,
    insights: [],
    downPaymentScenarios: [],
  };

  const financing = {
    changed$: financingChanged$.asObservable(),
    getPlan: vi.fn(() => of(plan as never)),
    comparison: vi.fn(() => of(comparison)),
    downPaymentFunding: vi.fn(() =>
      of({
        goalId: null,
        goalName: null,
        downPayment: 100000,
        savedAmount: 0,
        gap: 100000,
        hasGoal: false,
        pace: null,
        paceCoversDeadline: false,
      }),
    ),
    schedule: vi.fn(() => of({ items: [], total: 0, page: 1, pageSize: 24, interestSaved: null })),
    status: vi.fn(),
    syncExpenses: vi.fn(() => of({ created: 1, updated: 2, ignored: 0 })),
    contract: vi.fn(),
    cancelContract: vi.fn(),
    deleteProposal: vi.fn(),
    addExtraPayment: vi.fn(),
  };

  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn(), info: vi.fn() };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(FinancingPlanPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    financing.getPlan.mockReturnValue(of(plan as never));
    financing.comparison.mockReturnValue(of(comparison));

    await TestBed.configureTestingModule({
      imports: [FinancingPlanPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: FinancingService, useValue: financing },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
        {
          provide: ActivatedRoute,
          useValue: { paramMap: paramMap$.asObservable() },
        },
      ],
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should render plan header and proposal cards with ranking badges', async () => {
    await render();
    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Apartamento Centro');
    expect(text).toContain('Banco Alpha');
    expect(text).toContain('financing.badges.bestCet');
    expect(text).toContain('financing.badges.bestTotalCost');
  });

  it('should show comparison tab content', async () => {
    await render();
    const page = fixture.componentInstance as unknown as {
      activeTab: { set: (value: string) => void };
    };
    page.activeTab.set('comparison');
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('financing.comparison.totalCost');
    expect(fixture.nativeElement.textContent).toContain('Banco Alpha');
  });

  it('should open the contract modal', async () => {
    await render();
    const page = fixture.componentInstance as unknown as {
      openContract: () => void;
      contractOpen: () => boolean;
    };
    page.openContract();
    fixture.detectChanges();
    expect(page.contractOpen()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('financing.contract.title');
  });

  it('should show sync result toast message key', async () => {
    const contracted = {
      ...plan,
      status: FinancingPlanStatus.Contracted,
      contractedProposalId: 'pr1',
      firstInstallmentYear: 2026,
      firstInstallmentMonth: 1,
    };
    financing.getPlan.mockReturnValue(of(contracted as never));
    financing.status.mockReturnValue(
      of({
        paidInstallments: 2,
        remainingInstallments: 358,
        outstandingBalance: 390000,
        nextInstallmentAmount: 3400,
        nextInstallmentYear: 2026,
        nextInstallmentMonth: 3,
        totalPaid: 7000,
        remainingInterest: 180000,
        estimatedEndYear: 2056,
        estimatedEndMonth: 1,
        extrasInterestSaved: 1200,
      }),
    );

    await render();
    const page = fixture.componentInstance as unknown as {
      activeTab: { set: (value: string) => void };
      syncExpenses: () => void;
    };
    page.activeTab.set('tracking');
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('financing.tracking.paidByDateNotice');
    page.syncExpenses();
    fixture.detectChanges();
    expect(toastr.success).toHaveBeenCalled();
    expect(String(toastr.success.mock.calls[0]?.[0])).toContain('financing.tracking.syncResult');
  });
});
