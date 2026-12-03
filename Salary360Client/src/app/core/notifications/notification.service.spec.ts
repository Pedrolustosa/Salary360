import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { provideTranslateService, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of } from 'rxjs';
import { AuthService } from '../auth/auth.service';
import { Permission } from '../auth/enums/permission.enum';
import { LanguageService } from '../i18n/language.service';
import { AlertService } from '../../features/alerts/services/alert.service';
import { IncomingNotification } from './types/incoming-notification.type';
import { NotificationService } from './notification.service';

describe('NotificationService alerts', () => {
  const taps = new Subject<void>();
  const toastr = {
    error: vi.fn(() => ({ onTap: taps })),
    warning: vi.fn(() => ({ onTap: taps })),
    info: vi.fn(() => ({ onTap: taps })),
  };
  const alerts = { refreshSummary: vi.fn(() => of({ unreadCount: 1 })) };
  const auth = { hasPermission: vi.fn(() => true), session: vi.fn(() => null) };

  interface Internals {
    receive(notification: IncomingNotification): void;
  }

  beforeEach(() => {
    vi.clearAllMocks();
    auth.hasPermission.mockReset();
    auth.hasPermission.mockReturnValue(true);
    TestBed.configureTestingModule({
      providers: [
        NotificationService,
        provideHttpClient(),
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
        { provide: AlertService, useValue: alerts },
      ],
    });
    TestBed.inject(TranslateService);
  });

  it('should toast a created alert and open the center on tap', () => {
    const router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const service = TestBed.inject(NotificationService) as unknown as Internals;

    service.receive({
      id: 'n1',
      type: 'alert.created',
      title: 'Alert',
      message: 'fallback',
      createdAtUtc: '2026-12-03T12:00:00Z',
      code: 'expenses_overdue',
      severity: 'Critical',
      params: { count: 2 },
    });

    expect(toastr.error).toHaveBeenCalled();
    expect(alerts.refreshSummary).toHaveBeenCalled();
    taps.next();
    expect(router.navigate).toHaveBeenCalledWith(['/alerts']);
  });

  it('should toast a summary', () => {
    auth.hasPermission.mockImplementation((permission?: Permission) => permission === Permission.AlertsView);
    const service = TestBed.inject(NotificationService) as unknown as Internals;
    service.receive({
      id: 'n2',
      type: 'alert.summary',
      title: 'Alert',
      message: 'fallback',
      createdAtUtc: '2026-12-03T12:00:00Z',
      count: 6,
    });
    expect(toastr.warning).toHaveBeenCalled();
  });

  it('should ignore alert toasts without permission', () => {
    auth.hasPermission.mockReturnValue(false);
    const service = TestBed.inject(NotificationService) as unknown as Internals;
    service.receive({
      id: 'n3',
      type: 'alert.created',
      title: 'Alert',
      message: 'fallback',
      createdAtUtc: '2026-12-03T12:00:00Z',
      severity: 'Warning',
      code: 'goal_behind',
    });
    expect(toastr.warning).not.toHaveBeenCalled();
    expect(alerts.refreshSummary).not.toHaveBeenCalled();
  });
});
