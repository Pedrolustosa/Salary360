import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { AllocationSituation } from '../../enums/allocation-situation.enum';
import { DashboardSummary } from '../../interfaces/dashboard-summary.interface';
import { DashboardKpis } from './dashboard-kpis';

describe('DashboardKpis', () => {
  let fixture: ComponentFixture<DashboardKpis>;

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  const summary: DashboardSummary = {
    year: 2026,
    month: 11,
    hasSalary: true,
    netAmount: 8000,
    expensesTotal: 3200,
    committedPercent: 40,
    plannedSavings: 1000,
    freeAmount: 3800,
    allocationSituation: AllocationSituation.Balanced,
    hasAllocation: true,
    investedCurrentValue: null,
    portfolioResult: null,
    outstandingBalance: null,
    monthInstallmentsTotal: 900,
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardKpis],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardKpis);
  });

  it('should show loading', () => {
    fixture.componentRef.setInput('loading', true);
    fixture.detectChanges();
    expect(root().querySelector('app-skeleton')).not.toBeNull();
  });

  it('should show error', () => {
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.states.error');
  });

  it('should show kpis with data', async () => {
    fixture.componentRef.setInput('summary', summary);
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('dashboard.kpis.net');
    expect(text).toContain('8.000');
  });

  it('should omit expenses and installments when disabled', async () => {
    fixture.componentRef.setInput('summary', summary);
    fixture.componentRef.setInput('showExpenses', false);
    fixture.componentRef.setInput('showFinancing', false);
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).not.toContain('dashboard.kpis.expenses');
    expect(text).not.toContain('dashboard.kpis.installments');
  });

  it('emits retry from the error state', () => {
    const retry = vi.fn();
    fixture.componentInstance.retry.subscribe(retry);
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    (root().querySelector('button') as HTMLButtonElement).click();
    expect(retry).toHaveBeenCalled();
  });

  it('shows em dashes when summary amounts are missing', async () => {
    fixture.componentRef.setInput('summary', {
      ...summary,
      netAmount: null,
      expensesTotal: null,
      freeAmount: null,
      monthInstallmentsTotal: null,
      committedPercent: null,
    });
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('—');
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput('summary', summary);
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('8.000');
  });
});