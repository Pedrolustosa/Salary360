import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import {
  createFinancing,
  createGoalsOverview,
  createInvestments,
} from '../../testing/dashboard-fixtures';
import { DashboardNetWorthCard } from './dashboard-net-worth-card';

describe('DashboardNetWorthCard', () => {
  let fixture: ComponentFixture<DashboardNetWorthCard>;

  interface Internals {
    loading: () => boolean;
    error: () => boolean;
    netWorth: () => number;
    estimated: () => boolean;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardNetWorthCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardNetWorthCard);
  });

  it('renders the loading skeleton when a visible section is loading', () => {
    fixture.componentRef.setInput('investmentsLoading', true);
    fixture.detectChanges();
    expect(internals().loading()).toBe(true);
    expect(root().querySelector('app-skeleton')).not.toBeNull();
  });

  it('ignores loading on hidden sections', () => {
    fixture.componentRef.setInput('showInvestments', false);
    fixture.componentRef.setInput('investmentsLoading', true);
    fixture.detectChanges();
    expect(internals().loading()).toBe(false);
  });

  it('renders the error state and emits retry', () => {
    const retry = vi.fn();
    fixture.componentInstance.retry.subscribe(retry);
    fixture.componentRef.setInput('goalsError', true);
    fixture.detectChanges();
    expect(internals().error()).toBe(true);
    expect(root().textContent).toContain('dashboard.states.error');
    (root().querySelector('button') as HTMLButtonElement).click();
    expect(retry).toHaveBeenCalled();
  });

  it('computes net worth as investments plus goals minus financing', async () => {
    fixture.componentRef.setInput('investments', createInvestments({ totalCurrentValue: 10000 }));
    fixture.componentRef.setInput('goalsOverview', createGoalsOverview({ totalSaved: 2000 }));
    fixture.componentRef.setInput('financing', createFinancing({ totalOutstandingBalance: 3000 }));
    fixture.detectChanges();
    await fixture.whenStable();
    expect(internals().netWorth()).toBe(9000);
    expect(root().textContent).toContain('9.000');
    expect(root().textContent).toContain('dashboard.netWorth.investments');
    expect(root().textContent).toContain('dashboard.netWorth.goals');
    expect(root().textContent).toContain('dashboard.netWorth.debt');
  });

  it('excludes hidden sections from the net worth total and breakdown', async () => {
    fixture.componentRef.setInput('investments', createInvestments({ totalCurrentValue: 10000 }));
    fixture.componentRef.setInput('goalsOverview', createGoalsOverview({ totalSaved: 2000 }));
    fixture.componentRef.setInput('financing', createFinancing({ totalOutstandingBalance: 3000 }));
    fixture.componentRef.setInput('showFinancing', false);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(internals().netWorth()).toBe(12000);
    expect(root().textContent).not.toContain('dashboard.netWorth.debt');
  });

  it('marks the portfolio as estimated when value is from cost', async () => {
    fixture.componentRef.setInput(
      'investments',
      createInvestments({ isEstimatedFromCost: true, totalCurrentValue: 10000 }),
    );
    fixture.detectChanges();
    await fixture.whenStable();
    expect(internals().estimated()).toBe(true);
    expect(root().textContent).toContain('dashboard.netWorth.estimated');
  });

  it('allows a zero total when all sources are missing', async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    expect(internals().netWorth()).toBe(0);
    expect(root().textContent).toContain('0');
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput('investments', createInvestments({ totalCurrentValue: 10000 }));
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('10.000');
  });
});
