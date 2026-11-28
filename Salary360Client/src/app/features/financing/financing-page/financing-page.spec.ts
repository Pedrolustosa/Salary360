import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { GoalService } from '../../goals/services/goal.service';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { FinancingService } from '../services/financing.service';
import { FinancingPage } from './financing-page';

describe('FinancingPage', () => {
  let fixture: ComponentFixture<FinancingPage>;
  const financingChanged$ = new Subject<void>();

  const financing = {
    changed$: financingChanged$.asObservable(),
    overview: vi.fn(),
    listPlans: vi.fn(),
    draft: vi.fn(() => null),
    clearDraft: vi.fn(),
    deletePlan: vi.fn(),
    getPlan: vi.fn(),
    createPlan: vi.fn(),
    updatePlan: vi.fn(),
  };

  const goals = {
    list: vi.fn(() => of({ items: [], page: 1, pageSize: 100, totalCount: 0 })),
  };

  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn(), info: vi.fn() };

  const overview = {
    totalOutstandingBalance: 250000,
    nextInstallmentsTotal: 3200,
    percentOfNetSalary: 28.5,
    netSalary: 11200,
    contractedPlansCount: 1,
  };

  const plan = {
    id: 'p1',
    name: 'Apartamento Centro',
    assetType: 'Property',
    assetValue: 500000,
    downPayment: 100000,
    termMonths: 360,
    status: FinancingPlanStatus.Planning,
    proposalCount: 2,
    contractedProposalId: null,
    downPaymentGoalId: null,
    updatedAtUtc: '2026-01-01T00:00:00Z',
  };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(FinancingPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    financing.listPlans.mockReturnValue(of([]));
    financing.overview.mockReturnValue(of(overview));
    financing.draft.mockReturnValue(null);

    await TestBed.configureTestingModule({
      imports: [FinancingPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: FinancingService, useValue: financing },
        { provide: GoalService, useValue: goals },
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
    expect(fixture.nativeElement.textContent).toContain('financing.empty');
  });

  it('should show overview stats and plan cards', async () => {
    financing.listPlans.mockReturnValue(of([plan]));
    await render();

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Apartamento Centro');
    expect(text).toContain('financing.stats.outstanding');
    expect(text).toContain('financing.status.Planning');
  });

  it('should show the list error state', async () => {
    financing.listPlans.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('financing.states.errorList');
  });

  it('should show the overview error state', async () => {
    financing.overview.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('financing.states.errorList');
  });
});
