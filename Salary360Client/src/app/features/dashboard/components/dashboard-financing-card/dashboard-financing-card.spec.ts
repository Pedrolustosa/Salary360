import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { createFinancing } from '../../testing/dashboard-fixtures';
import { DashboardFinancingCard } from './dashboard-financing-card';

describe('DashboardFinancingCard', () => {
  let fixture: ComponentFixture<DashboardFinancingCard>;

  interface Internals {
    percent: (value: number | null | undefined) => string;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardFinancingCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardFinancingCard);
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

  it('renders the empty state', () => {
    fixture.componentRef.setInput('data', null);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.financing.empty');
  });

  it('renders financing totals, plan links and view-all', async () => {
    fixture.componentRef.setInput('data', createFinancing());
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('dashboard.financing.outstanding');
    expect(text).toContain('Home loan');
    expect(text).toContain('3.000');
    expect(root().querySelector('a[href="/financing/plans/plan-1"]')).not.toBeNull();
    expect(root().querySelector('a[href="/financing"]')).not.toBeNull();
  });

  it('hides the plan list when plans are empty', () => {
    fixture.componentRef.setInput('data', createFinancing({ plans: [] }));
    fixture.detectChanges();
    expect(root().querySelector('ul')).toBeNull();
    expect(root().querySelector('a[href="/financing"]')).not.toBeNull();
  });

  it('formats a null percent of net as an em dash', () => {
    fixture.detectChanges();
    expect(internals().percent(null)).toBe('—');
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput('data', createFinancing());
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('3.000');
  });
});
