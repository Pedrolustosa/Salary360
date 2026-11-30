import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { AuthService } from '../../../../core/auth/auth.service';
import { DashboardGettingStarted } from './dashboard-getting-started';

describe('DashboardGettingStarted', () => {
  let fixture: ComponentFixture<DashboardGettingStarted>;
  const auth = { hasPermission: vi.fn(() => true) };

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    auth.hasPermission.mockReturnValue(true);
    await TestBed.configureTestingModule({
      imports: [DashboardGettingStarted],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), { provide: AuthService, useValue: auth }],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardGettingStarted);
    fixture.componentRef.setInput('year', 2026);
    fixture.componentRef.setInput('month', 11);
  });

  it('should show salary cta when allowed', () => {
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.gettingStarted.cta');
    expect(root().querySelector('a[href="/salaries/new"]')).not.toBeNull();
  });

  it('should show no permission message when create is denied', () => {
    auth.hasPermission.mockReturnValue(false);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.gettingStarted.noPermission');
    expect(root().querySelector('a[href="/salaries/new"]')).toBeNull();
  });
});