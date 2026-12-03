import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EMPTY, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { LanguageService } from '../../../core/i18n/language.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';
import { GoalService } from '../../goals/services/goal.service';
import { InvestmentService } from '../../../core/investments/investment.service';
import { AllocationLineType } from '../enums/allocation-line-type.enum';
import { AllocationService } from '../services/allocation.service';
import { AllocationsPage } from './allocations-page';

describe('AllocationsPage', () => {
  let fixture: ComponentFixture<AllocationsPage>;

  const allocations = { get: vi.fn(), save: vi.fn(), copy: vi.fn() };
  const goals = { changed$: EMPTY, list: vi.fn() };
  const investments = { changed$: EMPTY, list: vi.fn() };
  const auth = { hasPermission: vi.fn(() => true) };
  const toastr = { success: vi.fn(), warning: vi.fn() };

  interface Internals {
    addLine(type: AllocationLineType): void;
    form: {
      controls: {
        reserve: {
          controls: {
            controls: {
              name: { value: string; setValue(value: string): void };
              goalId: { setValue(value: string): void };
            };
          }[];
        };
        investment: {
          controls: {
            controls: {
              name: { value: string; setValue(value: string): void };
              investmentId: { setValue(value: string): void };
            };
          }[];
        };
      };
    };
    rows(type: AllocationLineType): unknown[];
    hasInvalidGoalLink(row: unknown): boolean;
    hasInvalidInvestmentLink(row: unknown): boolean;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  const activeGoal = { id: 'g1', name: 'Trip' };
  const activeInvestment = { id: 'i1', name: 'Tesouro Selic', currentValue: 1000 };

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(AllocationsPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(300);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    allocations.get.mockReturnValue(of(null));
    goals.list.mockReturnValue(of({ items: [activeGoal], page: 1, pageSize: 50, totalCount: 1 }));
    investments.list.mockReturnValue(of({ items: [activeInvestment], page: 1, pageSize: 50, totalCount: 1 }));

    await TestBed.configureTestingModule({
      imports: [AllocationsPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        LanguageService,
        { provide: AllocationService, useValue: allocations },
        { provide: GoalService, useValue: goals },
        { provide: InvestmentService, useValue: investments },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
        {
          provide: FinancialProfileService,
          useValue: {
            needsPercent: signal(50),
            wantsPercent: signal(30),
            futurePercent: signal(20),
          },
        },
      ],
    }).compileComponents();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should show the empty state when there is no allocation', async () => {
    await render();
    expect(fixture.nativeElement.textContent).toContain('allocations.empty');
  });

  it('should show the error state', async () => {
    allocations.get.mockReturnValue(throwError(() => new Error('fail')));
    await render();
    expect(fixture.nativeElement.textContent).toContain('allocations.states.error');
  });

  it('should fill the line name with the goal name when empty', async () => {
    await render();
    internals().addLine(AllocationLineType.Reserve);
    const row = internals().form.controls.reserve.controls[0];

    row.controls.goalId.setValue('g1');

    expect(row.controls.name.value).toBe('Trip');
  });

  it('should fill the line name with the investment name when empty', async () => {
    await render();
    internals().addLine(AllocationLineType.Investment);
    const row = internals().form.controls.investment.controls[0];

    row.controls.investmentId.setValue('i1');

    expect(row.controls.name.value).toBe('Tesouro Selic');
  });

  it('should keep a typed line name when selecting a goal', async () => {
    await render();
    internals().addLine(AllocationLineType.Reserve);
    const row = internals().form.controls.reserve.controls[0];
    row.controls.name.setValue('My reserve');

    row.controls.goalId.setValue('g1');

    expect(row.controls.name.value).toBe('My reserve');
  });

  it('should warn when a linked goal is invalid', async () => {
    allocations.get.mockReturnValue(
      of({
        id: 'a1',
        year: 2026,
        month: 11,
        totalReserve: 100,
        totalInvestment: 0,
        totalAllocated: 100,
        createdAtUtc: '',
        updatedAtUtc: '',
        lines: [
          {
            id: 'l1',
            name: 'Old',
            type: 'Reserve',
            amount: 100,
            order: 0,
            goalId: 'gone',
            goalName: null,
            investmentId: null,
            investmentName: null,
          },
        ],
      }),
    );
    await render();

    expect(fixture.nativeElement.textContent).toContain('allocations.invalidGoalLink');
  });

  it('should warn when a linked investment is invalid', async () => {
    allocations.get.mockReturnValue(
      of({
        id: 'a1',
        year: 2026,
        month: 11,
        totalReserve: 0,
        totalInvestment: 100,
        totalAllocated: 100,
        createdAtUtc: '',
        updatedAtUtc: '',
        lines: [
          {
            id: 'l1',
            name: 'Old',
            type: 'Investment',
            amount: 100,
            order: 0,
            goalId: null,
            goalName: null,
            investmentId: 'gone',
            investmentName: null,
          },
        ],
      }),
    );
    await render();

    expect(fixture.nativeElement.textContent).toContain('allocations.invalidInvestmentLink');
  });
});
