import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { InvestmentService } from '../../../core/investments/investment.service';
import { InvestmentsPage } from './investments-page';

describe('InvestmentsPage', () => {
  let fixture: ComponentFixture<InvestmentsPage>;
  const investmentChanged$ = new Subject<void>();

  const investments = {
    changed$: investmentChanged$.asObservable(),
    list: vi.fn(),
    overview: vi.fn(),
    series: vi.fn(),
    setArchived: vi.fn(),
    delete: vi.fn(),
    get: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    addMovement: vi.fn(),
    setValuation: vi.fn(),
  };
  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn(), info: vi.fn() };

  const overview = {
    investmentCount: 1,
    totalNetInvested: 1000,
    totalCurrentValue: 1200,
    totalResult: 200,
    returnPercent: 20,
    isEstimatedFromCost: false,
    byClass: [{ key: 'FixedIncome', value: 1200, sharePercent: 100 }],
    byType: [{ key: 'Treasury', value: 1200, sharePercent: 100 }],
    holdings: [],
    contributedThisMonth: 100,
    plannedThisMonth: 200,
    realReturnPercent: null,
    inflationAvailable: false,
    insights: [],
  };

  const item = {
    id: 'i1',
    name: 'Tesouro Selic',
    type: 'Treasury',
    class: 'FixedIncome',
    institution: 'Broker',
    colorKey: 'Teal',
    iconKey: 'Banknotes',
    isArchived: false,
    netInvested: 1000,
    currentValue: 1200,
    valueAsOfYear: 2026,
    valueAsOfMonth: 11,
    isEstimatedFromCost: false,
    result: 200,
    returnPercent: 20,
    shareOfPortfolioPercent: 100,
    plannedThisMonth: 200,
    contributedThisMonth: 0,
    pendingThisMonth: 200,
    notes: null,
    createdAtUtc: '',
    updatedAtUtc: '',
  };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(InvestmentsPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    investments.list.mockReturnValue(of({ items: [], page: 1, pageSize: 12, totalCount: 0 }));
    investments.overview.mockReturnValue(of(overview));
    investments.series.mockReturnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [InvestmentsPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: InvestmentService, useValue: investments },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should show the empty state', async () => {
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.empty.Active');
  });

  it('should show investment cards with pending action', async () => {
    investments.list.mockReturnValue(of({ items: [item], page: 1, pageSize: 12, totalCount: 1 }));
    await render();

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Tesouro Selic');
    expect(text).toContain('investments.registerPending');
  });

  it('should show the list error state', async () => {
    investments.list.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.states.error');
  });

  it('should show the overview error state', async () => {
    investments.overview.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.states.error');
  });

  it('should show the inflation unavailable warning', async () => {
    await render();
    expect(fixture.nativeElement.textContent).toContain('investments.inflation.unavailable');
  });

  it('should show the real return hint when inflation is available', async () => {
    investments.overview.mockReturnValue(
      of({
        ...overview,
        inflationAvailable: true,
        realReturnPercent: 12.5,
      }),
    );
    await render();

    const text = fixture.nativeElement.textContent as string;
    expect(text).not.toContain('investments.inflation.unavailable');
    expect(text).toMatch(/investments\.stats\.realReturn|nominal/);
  });
});
