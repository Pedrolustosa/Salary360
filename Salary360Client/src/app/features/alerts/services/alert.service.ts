import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { withoutErrorToast } from '../../../core/api/api-error';
import { environment } from '../../../../environments/environment';
import { AlertCategory } from '../enums/alert-category.enum';
import { AlertSeverity } from '../enums/alert-severity.enum';
import { AlertStatus } from '../enums/alert-status.enum';
import { Alert } from '../interfaces/alert.interface';
import { AlertPreferences, SaveAlertPreferencesRequest } from '../interfaces/alert-preferences.interface';
import { AlertsSummary } from '../interfaces/alerts-summary.interface';
import { EvaluateAlertsResult } from '../interfaces/evaluate-alerts-result.interface';
import { PagedAlerts } from '../interfaces/paged-alerts.interface';

export interface ListAlertsQuery {
  status?: AlertStatus | null;
  category?: AlertCategory | null;
  severity?: AlertSeverity | null;
  unreadOnly?: boolean;
  page?: number;
  pageSize?: number;
}

@Injectable({ providedIn: 'root' })
export class AlertService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/alerts`;
  private readonly changedSubject = new Subject<void>();
  private readonly summaryState = signal<AlertsSummary | null>(null);

  readonly summary = this.summaryState.asReadonly();
  readonly changed$ = this.changedSubject.asObservable();

  clearSummary(): void {
    this.summaryState.set(null);
  }

  refreshSummary(): Observable<AlertsSummary> {
    return this.http.get<AlertsSummary>(`${this.baseUrl}/summary`, { context: withoutErrorToast() }).pipe(
      tap((summary) => this.summaryState.set(summary)),
    );
  }

  list(query: ListAlertsQuery): Observable<PagedAlerts> {
    let params = new HttpParams();
    if (query.status) params = params.set('status', query.status);
    if (query.category) params = params.set('category', query.category);
    if (query.severity) params = params.set('severity', query.severity);
    if (query.unreadOnly) params = params.set('unreadOnly', 'true');
    if (query.page) params = params.set('page', String(query.page));
    if (query.pageSize) params = params.set('pageSize', String(query.pageSize));
    return this.http.get<PagedAlerts>(this.baseUrl, { params, context: withoutErrorToast() });
  }

  getPreferences(): Observable<AlertPreferences> {
    return this.http.get<AlertPreferences>(`${this.baseUrl}/preferences`, { context: withoutErrorToast() });
  }

  savePreferences(request: SaveAlertPreferencesRequest): Observable<AlertPreferences> {
    return this.http
      .put<AlertPreferences>(`${this.baseUrl}/preferences`, request)
      .pipe(tap(() => this.changedSubject.next()));
  }

  markRead(id: string): Observable<Alert> {
    return this.http.post<Alert>(`${this.baseUrl}/${id}/read`, {}).pipe(tap(() => this.notifyChanged()));
  }

  markAllRead(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/read-all`, {}).pipe(tap(() => this.notifyChanged()));
  }

  dismiss(id: string): Observable<Alert> {
    return this.http.post<Alert>(`${this.baseUrl}/${id}/dismiss`, {}).pipe(tap(() => this.notifyChanged()));
  }

  restore(id: string): Observable<Alert> {
    return this.http.post<Alert>(`${this.baseUrl}/${id}/restore`, {}).pipe(tap(() => this.notifyChanged()));
  }

  snooze(id: string, days: number): Observable<Alert> {
    return this.http.post<Alert>(`${this.baseUrl}/${id}/snooze`, { days }).pipe(tap(() => this.notifyChanged()));
  }

  evaluate(): Observable<EvaluateAlertsResult> {
    return this.http.post<EvaluateAlertsResult>(`${this.baseUrl}/evaluate`, {}).pipe(tap(() => this.notifyChanged()));
  }

  private notifyChanged(): void {
    this.changedSubject.next();
    this.refreshSummary().subscribe();
  }
}