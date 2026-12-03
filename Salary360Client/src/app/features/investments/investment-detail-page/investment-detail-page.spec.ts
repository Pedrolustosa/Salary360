import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';
import { InvestmentService } from '../../../core/investments/investment.service';
import { InvestmentDetailPage } from './investment-detail-page';

describe('InvestmentDetailPage', () => {
  let fixture: ComponentFixture<InvestmentDetailPage>;
  const investmentChanged$ = new Subject<void>();

  const detail = {
    id: 'i1',
    name: 'Tesouro Selic',
    type: 'Treasury',
    class: 'FixedIncome',
    institution: 'Broker',
    colorKey: 'Teal',
    iconKey: 'Banknotes',
    isArchived: false,
    netInvested: 1000,
    currentValue: 1000,
    valueAsOfYear: null,
    valueAsOfMonth: null,
    isEstimatedFromCost: true,
    result: 0,
    returnPercent: 0,
    shareOfPortfolioPercent: 100,
    plannedThisMonth: 200,
    contributedThisMonth: 0,
    pendingThisMonth: 200,
    notes: null,
    series: [{ year: 2026, month: 11, currentValue: 1000, netInvested: 1000, isEstimatedFromCost: true }],
    monthlyReturns: [{ year: 2026, month: 11, returnPercent: 1.9 }],
    createdAtUtc: '',
    updatedAtUtc: '',
  };

  const investments = {
    changed$: investmentChanged$.asObservable(),
    get: vi.fn(),
    listMovements: vi.fn(),
    listValuations: vi.fn(),
    projection: vi.fn(),
    setArchived: vi.fn(),
    delete: vi.fn(),
    deleteMovement: vi.fn(),
    deleteValuation: vi.fn(),
  };
  const profileLoaded = signal(false);
  const profileHorizon = signal(12);
  const profileRate = signal<number | null>(null);
  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn(), info: vi.fn() };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(InvestmentDetailPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    profileLoaded.set(false);
    profileHorizon.set(12);
    profileRate.set(null);
    investments.get.mockReturnValue(of(detail));
    investments.listMovements.mockReturnValue(of({ items: [], page: 1, pageSize: 10, totalCount: 0 }));
    investments.listValuations.mockReturnValue(of({ items: [], page: 1, pageSize: 10, totalCount: 0 }));
    investments.projection.mockReturnValue(
      of({
        startValue: 1000,
        monthlyContribution: 100,
        horizonMonths: 12,
        scenarios: [],
        series: [],
      }),
    );

    await TestBed.configureTestingModule({
      imports: [InvestmentDetailPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: InvestmentService, useValue: investments },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
        {
          provide: FinancialProfileService,
          useValue: {
            loaded: profileLoaded,
            horizonMonths: profileHorizon,
            annualRate: profileRate,
          },
        },
        {
          provide: ActivatedRoute,
          useValue: { paramMap: of(convertToParamMap({ id: 'i1' })) },
        },
      ],
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should show the loading skeleton then the detail', async () => {
    await render();
    expect(fixture.nativeElement.textContent).toContain('Tesouro Selic');
    expect(fixture.nativeElement.textContent).toContain('investments.estimation.badge');
  });

  it('should show the error state with retry', async () => {
    investments.get.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.states.error');
    expect(fixture.nativeElement.textContent).toContain('investments.states.retry');
  });

  it('should show the not found state', async () => {
    investments.get.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 404 })));
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.states.notFound');
  });

  it('should show Dietz approximation on the overview tab', async () => {
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.returns.approximation');
  });

  it('should show the projection disclaimer on the projection tab', async () => {
    await render();
    const page = fixture.componentInstance as unknown as { activeTab: { set(value: string): void } };
    page.activeTab.set('projection');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('investments.projection.disclaimer');
  });

  it('should seed the projection horizon and rate from the profile', async () => {
    profileLoaded.set(true);
    profileHorizon.set(18);
    profileRate.set(7.5);
    await render();
    const page = fixture.componentInstance as unknown as {
      projectionHorizon(): number | null;
      projectionRate(): number | null;
    };
    expect(page.projectionHorizon()).toBe(18);
    expect(page.projectionRate()).toBe(7.5);
  });
});
