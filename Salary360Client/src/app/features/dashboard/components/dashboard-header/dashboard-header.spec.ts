import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { AuthService } from '../../../../core/auth/auth.service';
import { LanguageService } from '../../../../core/i18n/language.service';
import { MonthYearValue } from '../../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { DashboardHeader } from './dashboard-header';

describe('DashboardHeader', () => {
  let fixture: ComponentFixture<DashboardHeader>;
  const auth = { hasPermission: vi.fn<(...args: unknown[]) => boolean>(() => true) };
  const competence: MonthYearValue = { year: 2026, month: 11 };

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    auth.hasPermission.mockReturnValue(true);
    await TestBed.configureTestingModule({
      imports: [DashboardHeader],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: AuthService, useValue: auth },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardHeader);
    fixture.componentRef.setInput('competence', competence);
    fixture.componentRef.setInput('pickerValue', competence);
  });

  it('renders the title and competence label', () => {
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.title');
    expect(root().textContent).toMatch(/2026/);
  });

  it('exposes accessible labels on previous and next controls', () => {
    fixture.detectChanges();
    expect(root().querySelector('button[aria-label="dashboard.competence.prev"]')).not.toBeNull();
    expect(root().querySelector('button[aria-label="dashboard.competence.next"]')).not.toBeNull();
  });

  it('emits prev, next and current month from the competence controls', () => {
    const prev = vi.fn();
    const next = vi.fn();
    const currentMonth = vi.fn();
    fixture.componentInstance.prev.subscribe(prev);
    fixture.componentInstance.next.subscribe(next);
    fixture.componentInstance.currentMonth.subscribe(currentMonth);
    fixture.detectChanges();
    (root().querySelector('button[aria-label="dashboard.competence.prev"]') as HTMLButtonElement).click();
    (root().querySelector('button[aria-label="dashboard.competence.next"]') as HTMLButtonElement).click();
    const current = Array.from(root().querySelectorAll('button')).find((button) =>
      (button.textContent ?? '').includes('dashboard.competence.current'),
    ) as HTMLButtonElement;
    current.click();
    expect(prev).toHaveBeenCalled();
    expect(next).toHaveBeenCalled();
    expect(currentMonth).toHaveBeenCalled();
  });

  it('emits competencePick when the picker changes', () => {
    const pick = vi.fn();
    fixture.componentInstance.competencePick.subscribe(pick);
    fixture.detectChanges();
    const nextValue: MonthYearValue = { year: 2026, month: 12 };
    (
      fixture.componentInstance as unknown as { onPicker: (value: MonthYearValue) => void }
    ).onPicker(nextValue);
    expect(pick).toHaveBeenCalledWith(nextValue);
  });

  it('shows all shortcuts when permissions allow', () => {
    fixture.detectChanges();
    expect(root().querySelector('a[href="/salaries/new"]')).not.toBeNull();
    expect(root().querySelector('a[href="/expenses"]')).not.toBeNull();
    expect(root().querySelector('a[href="/investments"]')).not.toBeNull();
    expect(root().querySelector('a[href="/financing/simulator"]')).not.toBeNull();
  });

  it('hides shortcuts when permissions are denied', () => {
    auth.hasPermission.mockReturnValue(false);
    fixture.detectChanges();
    expect(root().querySelector('a[href="/salaries/new"]')).toBeNull();
    expect(root().querySelector('a[href="/expenses"]')).toBeNull();
    expect(root().querySelector('a[href="/investments"]')).toBeNull();
    expect(root().querySelector('a[href="/financing/simulator"]')).toBeNull();
  });
});
