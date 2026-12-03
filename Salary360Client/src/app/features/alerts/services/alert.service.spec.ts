import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../../../core/api/api-error';
import { AlertSeverity } from '../enums/alert-severity.enum';
import { AlertStatus } from '../enums/alert-status.enum';
import { AlertService } from './alert.service';

describe('AlertService', () => {
  let service: AlertService;
  let controller: HttpTestingController;
  const base = `${environment.apiUrl}/alerts`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(AlertService);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('should load summary and list with skip toast', () => {
    service.refreshSummary().subscribe();
    const summary = controller.expectOne(`${base}/summary`);
    expect(summary.request.method).toBe('GET');
    expect(summary.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    summary.flush({ activeCount: 1, unreadCount: 1, criticalCount: 0, warningCount: 1, snoozedCount: 0 });
    expect(service.summary()?.unreadCount).toBe(1);

    service.list({ status: AlertStatus.Active, unreadOnly: true, page: 2, pageSize: 20 }).subscribe();
    const list = controller.expectOne(
      (req) => req.url === base && req.params.get('status') === 'Active' && req.params.get('unreadOnly') === 'true',
    );
    expect(list.request.context.get(SKIP_ERROR_TOAST)).toBe(true);
    list.flush({ items: [], total: 0, page: 2, pageSize: 20 });
  });

  it('should post lifecycle actions and refresh the summary', () => {
    service.dismiss('a1').subscribe();
    controller.expectOne(`${base}/a1/dismiss`).flush(alertBody());
    controller.expectOne(`${base}/summary`).flush(summaryBody());

    service.restore('a1').subscribe();
    controller.expectOne(`${base}/a1/restore`).flush(alertBody());
    controller.expectOne(`${base}/summary`).flush(summaryBody());

    service.snooze('a1', 7).subscribe();
    const snooze = controller.expectOne(`${base}/a1/snooze`);
    expect(snooze.request.body).toEqual({ days: 7 });
    snooze.flush(alertBody());
    controller.expectOne(`${base}/summary`).flush(summaryBody());

    service.markRead('a1').subscribe();
    controller.expectOne(`${base}/a1/read`).flush(alertBody());
    controller.expectOne(`${base}/summary`).flush(summaryBody());

    service.markAllRead().subscribe();
    controller.expectOne(`${base}/read-all`).flush(null);
    controller.expectOne(`${base}/summary`).flush(summaryBody());
  });

  it('should save preferences including language', () => {
    service
      .savePreferences({
        inAppEnabled: true,
        emailEnabled: false,
        minimumEmailSeverity: AlertSeverity.Warning,
        enabledCategories: 63,
        dueReminderLeadDays: 3,
        language: 'es-ES',
      })
      .subscribe();
    const request = controller.expectOne(`${base}/preferences`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(expect.objectContaining({ language: 'es-ES', dueReminderLeadDays: 3 }));
    request.flush({
      inAppEnabled: true,
      emailEnabled: false,
      minimumEmailSeverity: AlertSeverity.Warning,
      enabledCategories: 63,
      dueReminderLeadDays: 3,
      language: 'es-ES',
    });
  });

  function alertBody() {
    return {
      id: 'a1',
      code: 'expenses_overdue',
      category: 'Expenses',
      severity: 'Warning',
      status: 'Active',
      params: {},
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

  function summaryBody() {
    return { activeCount: 0, unreadCount: 0, criticalCount: 0, warningCount: 0, snoozedCount: 0 };
  }
});
