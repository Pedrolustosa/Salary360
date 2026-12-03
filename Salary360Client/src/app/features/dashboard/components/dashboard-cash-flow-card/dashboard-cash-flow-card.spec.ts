import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService, TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { BarChartDataset } from '../../../../shared/bar-chart/interfaces/bar-chart-dataset.interface';
import { DashboardCashFlow } from '../../interfaces/dashboard-cash-flow.interface';
import { DashboardCashFlowCard } from './dashboard-cash-flow-card';

describe('DashboardCashFlowCard', () => {
  let fixture: ComponentFixture<DashboardCashFlowCard>;

  interface Internals {
    labels: () => string[];
    datasets: () => BarChartDataset[];
    empty: () => boolean;
    yFormatter: (value: number) => string;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardCashFlowCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardCashFlowCard);
    TestBed.inject(TranslateService).use('pt-BR');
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

  it('should show empty', () => {
    fixture.componentRef.setInput('cashFlow', { points: [] });
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.cashFlow.empty');
    expect(internals().empty()).toBe(true);
  });

  it('should keep null gaps in chart datasets', () => {
    const cashFlow: DashboardCashFlow = {
      points: [
        { year: 2026, month: 9, netAmount: 1000, expensesTotal: 200, plannedSavings: 100, freeAmount: 800 },
        { year: 2026, month: 10, netAmount: null, expensesTotal: null, plannedSavings: null, freeAmount: null },
        { year: 2026, month: 11, netAmount: 1200, expensesTotal: 300, plannedSavings: 150, freeAmount: 750 },
      ],
    };
    fixture.componentRef.setInput('cashFlow', cashFlow);
    fixture.detectChanges();
    expect(internals().labels().length).toBe(3);
    const net = internals().datasets()[0].data;
    expect(net[0]).toBe(1000);
    expect(net[1]).toBeNull();
    expect(net[2]).toBe(1200);
    expect(internals().datasets()[1].data[0]).toBe(200);
    expect(internals().datasets()[2].data[2]).toBe(750);
  });

  it('emits retry from the error state', () => {
    const retry = vi.fn();
    fixture.componentInstance.retry.subscribe(retry);
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    (root().querySelector('button') as HTMLButtonElement).click();
    expect(retry).toHaveBeenCalled();
  });

  it('masks y-axis values when privacy mode is enabled', () => {
    fixture.detectChanges();
    TestBed.inject(PrivacyModeService).setEnabled(true);
    expect(internals().yFormatter(1000)).toBe('••••');
  });
});