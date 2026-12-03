import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { UpcomingItemKind } from '../../enums/upcoming-item-kind.enum';
import { createUpcoming, createUpcomingItem } from '../../testing/dashboard-fixtures';
import { DashboardUpcomingCard } from './dashboard-upcoming-card';

describe('DashboardUpcomingCard', () => {
  let fixture: ComponentFixture<DashboardUpcomingCard>;

  interface Internals {
    dueLabel: (year: number | null, month: number | null, day: number | null) => string;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardUpcomingCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardUpcomingCard);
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

  it('renders empty for null data', () => {
    fixture.componentRef.setInput('data', null);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.upcoming.empty');
  });

  it('renders empty for an empty items list', () => {
    fixture.componentRef.setInput('data', { items: [] });
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.upcoming.empty');
  });

  it('renders upcoming rows with kind, category, overdue styling and view-all', async () => {
    fixture.componentRef.setInput('data', createUpcoming());
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('Overdue bill');
    expect(text).toContain('dashboard.upcoming.kind.Expense');
    expect(text).toContain('Housing');
    expect(text).toContain('Car installment');
    expect(text).toContain('dashboard.upcoming.kind.FinancingInstallment');
    const overdue = Array.from(root().querySelectorAll('p.truncate')).find((node) =>
      (node.textContent ?? '').includes('Overdue bill'),
    ) as HTMLElement;
    expect(overdue.className).toContain('text-rose-600');
    expect(root().querySelector('a[href="/expenses"]')).not.toBeNull();
  });

  it('formats due labels and falls back for missing parts', () => {
    fixture.detectChanges();
    expect(internals().dueLabel(null, 12, 5)).toBe('—');
    expect(internals().dueLabel(2026, null, 5)).toBe('—');
    expect(internals().dueLabel(2026, 12, null)).toMatch(/2026|dez|Dec|dic/i);
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput(
      'data',
      createUpcoming({
        items: [createUpcomingItem({ kind: UpcomingItemKind.Expense, amount: 1500 })],
      }),
    );
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('1.500');
  });
});
