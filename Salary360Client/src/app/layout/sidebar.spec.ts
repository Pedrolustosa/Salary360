import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { AuthService } from '../core/auth/auth.service';
import { Permission } from '../core/auth/enums/permission.enum';
import { AlertService } from '../features/alerts/services/alert.service';
import { Sidebar } from './sidebar';

describe('Sidebar alerts', () => {
  let fixture: ComponentFixture<Sidebar>;
  const auth = { hasPermission: vi.fn((_permission?: Permission) => true) };
  const summary = signal({ activeCount: 2, unreadCount: 4, criticalCount: 1, warningCount: 1, snoozedCount: 0 });

  beforeEach(async () => {
    auth.hasPermission.mockReturnValue(true);
    await TestBed.configureTestingModule({
      imports: [Sidebar],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        { provide: AuthService, useValue: auth },
        { provide: AlertService, useValue: { summary } },
      ],
    }).compileComponents();
  });

  function render(): void {
    fixture = TestBed.createComponent(Sidebar);
    fixture.componentRef.setInput('open', true);
    fixture.detectChanges();
  }

  it('should show the alerts entry and unread badge with permission', () => {
    render();
    expect(fixture.nativeElement.textContent).toContain('nav.alerts');
    expect(fixture.nativeElement.textContent).toContain('4');
  });

  it('should hide alerts without Alerts.View', () => {
    auth.hasPermission.mockImplementation((permission?: Permission) => permission !== Permission.AlertsView);
    render();
    expect(fixture.nativeElement.textContent).not.toContain('nav.alerts');
  });
});
