import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ExpenseCategoryService } from '../../expenses/services/expense-category.service';
import { GoalService } from '../../goals/services/goal.service';
import { FinancialProfile } from '../interfaces/financial-profile.interface';
import { FinancialProfileService } from '../services/financial-profile.service';
import { FinancialProfilePage } from './financial-profile-page';

describe('FinancialProfilePage', () => {
  let fixture: ComponentFixture<FinancialProfilePage>;
  const auth = { hasPermission: vi.fn((permission: Permission) => permission === Permission.FinancialProfileUpdate || permission === Permission.FinancialProfileView) };
  const api = {
    load: vi.fn(),
    indicators: vi.fn(() => of(emptyIndicators())),
    save: vi.fn(),
    reset: vi.fn(() => of(undefined)),
  };
  const categories = { list: vi.fn(() => of([{ id: 'c1', name: 'Rent', systemKey: 'housing' }])) };
  const goals = { list: vi.fn(() => of({ items: [], page: 1, pageSize: 100, totalCount: 0 })) };

  function page(): FinancialProfilePage & {
    form: { controls: Record<string, { setValue(value: unknown): void }> };
    canSave(): boolean;
    custom(): boolean;
    sumValid(): boolean;
    groups(): Record<string, string>;
    onGroup(change: { categoryId: string; group: string }): void;
    canDeactivate(): boolean;
    discardOpen(): boolean;
    restoreOpen(): boolean;
    askRestore(): void;
    confirmRestore(): void;
  } {
    return fixture.componentInstance as never;
  }

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(FinancialProfilePage);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    auth.hasPermission.mockImplementation((permission: Permission) =>
      permission === Permission.FinancialProfileUpdate
      || permission === Permission.FinancialProfileView
      || permission === Permission.ExpensesView
      || permission === Permission.GoalsView);
    api.load.mockReturnValue(of(savedProfile('FiftyThirtyTwenty', 50, 30, 20)));
    await TestBed.configureTestingModule({
      imports: [FinancialProfilePage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: FinancialProfileService, useValue: api },
        { provide: ExpenseCategoryService, useValue: categories },
        { provide: GoalService, useValue: goals },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: { success: vi.fn(), error: vi.fn() } },
      ],
    }).compileComponents();
  });

  it('should block save when the custom sum is not 100', async () => {
    await render();
    page().form.controls['allocationModel'].setValue('Custom');
    page().form.controls['needsPercent'].setValue('40');
    page().form.controls['wantsPercent'].setValue('30');
    page().form.controls['futurePercent'].setValue('20');
    fixture.detectChanges();
    expect(page().custom()).toBe(true);
    expect(page().sumValid()).toBe(false);
    expect(page().canSave()).toBe(false);
  });

  it('should classify a category and ask before leaving dirty changes', async () => {
    await render();
    page().onGroup({ categoryId: 'c1', group: 'Needs' });
    expect(page().groups()['c1']).toBe('Needs');
    expect(page().canDeactivate()).toBe(false);
    expect(page().discardOpen()).toBe(true);
  });

  it('should stay read only without update permission', async () => {
    auth.hasPermission.mockImplementation((permission: Permission) => permission === Permission.FinancialProfileView);
    await render();
    expect(page().canSave()).toBe(false);
    expect(fixture.nativeElement.querySelector('button.btn-primary')?.hasAttribute('disabled')).toBe(true);
  });

  it('should open the restore modal and call reset', async () => {
    await render();
    page().askRestore();
    fixture.detectChanges();
    expect(page().restoreOpen()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('financialProfile.restoreMessage');
    page().confirmRestore();
    expect(api.reset).toHaveBeenCalled();
  });
});

function savedProfile(model: 'Custom' | 'FiftyThirtyTwenty', needs: number, wants: number, future: number): FinancialProfile {
  return {
    isDefault: false,
    emergencyReserveMonths: 6,
    targetSavingsRatePercent: 20,
    allocationModel: model,
    needsPercent: needs,
    wantsPercent: wants,
    futurePercent: future,
    salaryPayday: 5,
    defaultSimulatorHorizonMonths: 12,
    defaultInvestmentAnnualRatePercent: null,
    privacyMode: false,
    defaultDashboardMonths: 6,
    notes: null,
    emergencyGoalId: null,
    categoryGroups: [],
    updatedAtUtc: null,
  };
}

function emptyIndicators() {
  return {
    year: 2026,
    month: 12,
    isDefault: false,
    emergencyReserve: null,
    savingsRate: null,
    budgetAdherence: null,
    omittedIndicators: [],
  };
}
