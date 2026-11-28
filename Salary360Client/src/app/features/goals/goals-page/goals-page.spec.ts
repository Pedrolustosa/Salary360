import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { AllocationService } from '../../allocations/services/allocation.service';
import { GoalService } from '../services/goal.service';
import { GoalsPage } from './goals-page';

describe('GoalsPage', () => {
  let fixture: ComponentFixture<GoalsPage>;
  const goalChanged$ = new Subject<void>();
  const allocationChanged$ = new Subject<void>();

  const goals = {
    changed$: goalChanged$.asObservable(),
    list: vi.fn(),
    overview: vi.fn(),
    setArchived: vi.fn(),
    delete: vi.fn(),
    get: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    addContribution: vi.fn(),
    updateContribution: vi.fn(),
  };
  const allocations = { changed$: allocationChanged$.asObservable() };
  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn(), info: vi.fn() };

  const overview = {
    totalTarget: 10000,
    totalSaved: 2500,
    overallProgress: 0.25,
    requiredMonthlyTotal: 500,
    plannedThisMonthTotal: 300,
    paceCounts: { Behind: 1, OnTrack: 2 },
    netAmount: 5000,
    requiredPercentOfNet: 10,
  };

  const goal = {
    id: 'g1',
    name: 'Trip to Japan',
    type: 'Travel',
    targetAmount: 10000,
    initialAmount: 0,
    savedAmount: 2500,
    progress: 0.25,
    remainingAmount: 7500,
    startYear: 2026,
    startMonth: 1,
    deadlineYear: 2027,
    deadlineMonth: 12,
    monthsRemaining: 13,
    requiredPerMonth: 577,
    pace: 'Behind',
    colorKey: 'Blue',
    iconKey: 'Sparkles',
    isArchived: false,
    isCompleted: false,
    plannedThisMonth: 300,
    contributedThisMonth: 0,
    pendingThisMonth: 300,
  };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(GoalsPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    goals.list.mockReturnValue(of({ items: [], page: 1, pageSize: 12, totalCount: 0 }));
    goals.overview.mockReturnValue(of(overview));

    await TestBed.configureTestingModule({
      imports: [GoalsPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: GoalService, useValue: goals },
        { provide: AllocationService, useValue: allocations },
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
    expect(fixture.nativeElement.textContent).toContain('goals.empty.Active');
  });

  it('should show goal cards with progress', async () => {
    goals.list.mockReturnValue(of({ items: [goal], page: 1, pageSize: 12, totalCount: 1 }));
    await render();

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Trip to Japan');
    expect(text).toContain('goals.registerPending');
    expect(fixture.nativeElement.querySelector('[role="progressbar"]')?.getAttribute('aria-valuenow')).toBe('25');
  });

  it('should show the list error state', async () => {
    goals.list.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('goals.states.error');
  });

  it('should show the overview error state', async () => {
    goals.overview.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('goals.states.error');
  });

  it('should reload when allocations change', async () => {
    await render();
    goals.overview.mockClear();
    allocationChanged$.next();
    await vi.advanceTimersByTimeAsync(300);
    expect(goals.overview).toHaveBeenCalled();
  });
});