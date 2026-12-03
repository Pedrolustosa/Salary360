import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { AllocationSituation } from '../../enums/allocation-situation.enum';
import { createAllocationTotals, createSummary } from '../../testing/dashboard-fixtures';
import { DashboardAllocationCard } from './dashboard-allocation-card';

describe('DashboardAllocationCard', () => {
  let fixture: ComponentFixture<DashboardAllocationCard>;

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardAllocationCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardAllocationCard);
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

  it('renders empty without a CTA when manage is denied', () => {
    fixture.componentRef.setInput('canManage', false);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.allocation.empty');
    expect(root().querySelector('a[href="/allocations"]')).toBeNull();
  });

  it('renders empty with a CTA when manage is allowed', () => {
    fixture.componentRef.setInput('canManage', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.allocation.cta');
    expect(root().querySelector('a[href="/allocations"]')).not.toBeNull();
  });

  it('renders allocation amounts and the balanced situation', async () => {
    fixture.componentRef.setInput('totals', createAllocationTotals());
    fixture.componentRef.setInput('summary', createSummary());
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('dashboard.allocation.reserve');
    expect(text).toContain('dashboard.allocation.situation.Balanced');
    expect(text).toContain('800');
    expect(text).toContain('700');
    expect(text).toContain('1.000');
  });

  it('renders the deficit situation with rose styling and situation key', () => {
    fixture.componentRef.setInput('totals', createAllocationTotals());
    fixture.componentRef.setInput(
      'summary',
      createSummary({ allocationSituation: AllocationSituation.Deficit }),
    );
    fixture.detectChanges();
    const badge = root().querySelector('span.rounded-full') as HTMLElement;
    expect(badge.className).toContain('rose');
    expect(badge.textContent).toContain('dashboard.allocation.situation.Deficit');
  });

  it('renders the surplus situation with emerald styling', () => {
    fixture.componentRef.setInput('totals', createAllocationTotals());
    fixture.componentRef.setInput(
      'summary',
      createSummary({ allocationSituation: AllocationSituation.Surplus }),
    );
    fixture.detectChanges();
    const badge = root().querySelector('span.rounded-full') as HTMLElement;
    expect(badge.className).toContain('emerald');
    expect(badge.textContent).toContain('dashboard.allocation.situation.Surplus');
  });

  it('masks money when privacy mode is enabled', async () => {
    fixture.componentRef.setInput('totals', createAllocationTotals());
    fixture.componentRef.setInput('summary', createSummary());
    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(root().textContent).toContain('••••');
    expect(root().textContent).not.toContain('800');
  });
});
