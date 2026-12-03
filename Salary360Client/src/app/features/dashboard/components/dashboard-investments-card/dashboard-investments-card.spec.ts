import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { createInvestments } from '../../testing/dashboard-fixtures';
import { DashboardInvestmentsCard } from './dashboard-investments-card';

describe('DashboardInvestmentsCard', () => {
  let fixture: ComponentFixture<DashboardInvestmentsCard>;

  interface Internals {
    labels: () => string[];
    values: () => number[];
    colors: () => string[];
  }

  function internals(): Internals {
    const instance = fixture.componentInstance as unknown as {
      labels: () => string[];
      values: () => number[];
      colors: () => string[];
    };
    return instance;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardInvestmentsCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardInvestmentsCard);
  });

  it('renders the loading skeleton', () => {
    fixture.componentRef.setInput('loading', true);
    fixture.detectChanges();
    expect(root().querySelector('app-skeleton')).not.toBeNull();
  });

  it('renders the error state and emits retry', () => {
    const retry = vi.fn();
    fixture.componentInstance.retry.subscribe(retry);
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.states.error');
    (root().querySelector('button') as HTMLButtonElement).click();
    expect(retry).toHaveBeenCalled();
  });

  it('renders empty with a CTA to investments', () => {
    fixture.componentRef.setInput('data', null);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.investments.empty');
    expect(root().querySelector('a[href="/investments"]')).not.toBeNull();
  });

  it('renders portfolio totals, estimated badge and chart slices', async () => {
    fixture.componentRef.setInput(
      'data',
      createInvestments({ isEstimatedFromCost: true, returnPercent: 11.11 }),
    );
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('dashboard.investments.estimated');
    expect(text).toContain('dashboard.investments.current');
    expect(text).toContain('10.000');
    expect(root().querySelector('app-doughnut-chart')).not.toBeNull();
    expect(internals().values()).toEqual([6000, 4000]);
    expect(internals().labels()).toEqual(['investments.type.Stocks', 'investments.type.FixedIncome']);
    expect(internals().colors()[0]).toBe('#a855f7');
    expect(root().querySelector('a[href="/investments"]')).not.toBeNull();
  });

  it('hides the chart when there are no class slices', () => {
    fixture.componentRef.setInput('data', createInvestments({ byClass: [] }));
    fixture.detectChanges();
    expect(root().querySelector('app-doughnut-chart')).toBeNull();
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput('data', createInvestments());
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('10.000');
  });
});
