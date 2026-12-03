import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, of, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { AlertStatus } from '../enums/alert-status.enum';
import { Alert } from '../interfaces/alert.interface';
import { AlertService } from '../services/alert.service';
import { AlertsPage } from './alerts-page';

describe('AlertsPage', () => {
  let fixture: ComponentFixture<AlertsPage> | undefined;
  const changed$ = new Subject<void>();
  const toastr = { success: vi.fn(), info: vi.fn(), warning: vi.fn(), error: vi.fn() };
  const auth = { hasPermission: vi.fn((permission?: Permission) => permission === Permission.AlertsUpdate || permission === Permission.AlertsView) };
  const alerts = {
    changed$,
    summary: signal(null),
    refreshSummary: vi.fn(),
    list: vi.fn(),
    evaluate: vi.fn(),
    dismiss: vi.fn(),
    restore: vi.fn(),
    snooze: vi.fn(),
    markRead: vi.fn(),
    markAllRead: vi.fn(),
    getPreferences: vi.fn(() => of(preferences())),
  };

  interface PageInternals {
    evaluateNow(): void;
    dismiss(alert: Alert): void;
    evaluateBlockedSeconds(): number;
  }

  function page(): PageInternals {
    return fixture!.componentInstance as unknown as PageInternals;
  }

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(AlertsPage);
    fixture.detectChanges();
    await vi.advanceTimersByTimeAsync(200);
    fixture.detectChanges();
  }

  beforeEach(async () => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    alerts.refreshSummary.mockReturnValue(of(summary()));
    alerts.list.mockReturnValue(of({ items: [], total: 0, page: 1, pageSize: 20 }));

    await TestBed.configureTestingModule({
      imports: [AlertsPage],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: AlertService, useValue: alerts },
        { provide: AuthService, useValue: auth },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();
  });

  afterEach(() => {
    fixture?.destroy();
    fixture = undefined;
    vi.useRealTimers();
  });

  it('should show a skeleton while the list is loading', () => {
    fixture = TestBed.createComponent(AlertsPage);
    fixture.detectChanges();
    expect(fixture!.nativeElement.querySelector('app-skeleton')).toBeTruthy();
  });

  it('should show the empty state', async () => {
    await render();
    expect(fixture!.nativeElement.textContent).toContain('alerts.states.allClear');
  });

  it('should show the error state', async () => {
    alerts.list.mockReturnValue(throwError(() => new Error('down')));
    alerts.refreshSummary.mockReturnValue(throwError(() => new Error('down')));
    await render();
    expect(fixture!.nativeElement.textContent).toContain('alerts.states.error');
  });

  it('should list alerts', async () => {
    alerts.list.mockReturnValue(of({ items: [sample()], total: 1, page: 1, pageSize: 20 }));
    await render();
    expect(fixture!.nativeElement.textContent).toContain('expenses_overdue');
  });

  it('should start the evaluate countdown from retryAfterSeconds', async () => {
    await render();
    alerts.evaluate.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 429,
            error: { code: 'evaluate_too_soon', retryAfterSeconds: 3 },
          }),
      ),
    );
    page().evaluateNow();
    fixture!.detectChanges();
    expect(page().evaluateBlockedSeconds()).toBe(3);
  });

  it('should filter by status', async () => {
    await render();
    alerts.list.mockClear();
    (fixture!.componentInstance as unknown as { onStatusChange(status: AlertStatus): void }).onStatusChange(AlertStatus.Snoozed);
    await vi.advanceTimersByTimeAsync(200);
    expect(alerts.list).toHaveBeenCalledWith(expect.objectContaining({ status: AlertStatus.Snoozed, page: 1 }));
  });
});

function summary() {
  return { activeCount: 0, unreadCount: 0, criticalCount: 0, warningCount: 0, snoozedCount: 0 };
}

function preferences() {
  return {
    inAppEnabled: true,
    emailEnabled: false,
    minimumEmailSeverity: 'Warning',
    enabledCategories: 63,
    dueReminderLeadDays: 3,
    language: 'pt-BR',
  };
}

function sample(): Alert {
  return {
    id: 'a1',
    code: 'expenses_overdue',
    category: 'Expenses' as Alert['category'],
    severity: 'Warning' as Alert['severity'],
    status: AlertStatus.Active,
    params: { count: 1 },
    competenceYear: 2026,
    competenceMonth: 12,
    createdAtUtc: '2026-12-03T12:00:00Z',
    updatedAtUtc: '2026-12-03T12:00:00Z',
    readAtUtc: null,
    snoozedUntilUtc: null,
    dismissedAtUtc: null,
    resolvedAtUtc: null,
    isUnread: true,
  };
}
