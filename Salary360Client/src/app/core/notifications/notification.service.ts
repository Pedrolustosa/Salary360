import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { TranslateService } from '@ngx-translate/core';
import { ActiveToast, ToastrService } from 'ngx-toastr';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AlertService } from '../../features/alerts/services/alert.service';
import { alertMessage } from '../../features/alerts/utils/format-alert-message';
import { AuthService } from '../auth/auth.service';
import { Permission } from '../auth/enums/permission.enum';
import { LanguageService } from '../i18n/language.service';
import { PrivacyModeService } from '../privacy/privacy-mode.service';
import { HubStatus } from './enums/hub-status.enum';
import { AppNotification } from './interfaces/app-notification.interface';
import { IncomingNotification } from './types/incoming-notification.type';

const RECEIVE_METHOD = 'ReceiveNotification';
const MAX_ITEMS = 50;

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly auth = inject(AuthService);
  private readonly http = inject(HttpClient);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly router = inject(Router);
  private readonly alerts = inject(AlertService);
  private connection?: HubConnection;

  private readonly itemsState = signal<AppNotification[]>([]);
  private readonly statusState = signal<HubStatus>(HubStatus.Disconnected);

  readonly items = this.itemsState.asReadonly();
  readonly status = this.statusState.asReadonly();
  readonly unreadCount = computed(() => this.itemsState().filter((item) => !item.read).length);

  async connect(): Promise<void> {
    if (this.connection && this.connection.state !== HubConnectionState.Disconnected) return;

    this.connection = new HubConnectionBuilder()
      .withUrl(environment.hubUrl, { accessTokenFactory: () => this.auth.session()?.accessToken ?? '' })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.None)
      .build();

    this.connection.on(RECEIVE_METHOD, (notification: IncomingNotification) => this.receive(notification));
    this.connection.onreconnecting(() => this.statusState.set(HubStatus.Reconnecting));
    this.connection.onreconnected(() => this.statusState.set(HubStatus.Connected));
    this.connection.onclose(() => this.statusState.set(HubStatus.Disconnected));

    this.statusState.set(HubStatus.Connecting);
    try {
      await this.connection.start();
      this.statusState.set(HubStatus.Connected);
    } catch {
      this.statusState.set(HubStatus.Disconnected);
    }
  }

  async disconnect(): Promise<void> {
    const connection = this.connection;
    this.connection = undefined;
    this.itemsState.set([]);
    this.statusState.set(HubStatus.Disconnected);
    if (connection) await connection.stop();
  }

  sendTest(): Observable<void> {
    return this.http.post<void>(`${environment.apiUrl}/notifications/test`, {});
  }

  markAllAsRead(): void {
    this.itemsState.update((items) => items.map((item) => ({ ...item, read: true })));
  }

  markAsRead(id: string): void {
    this.itemsState.update((items) => items.map((item) => (item.id === id ? { ...item, read: true } : item)));
  }

  clear(): void {
    this.itemsState.set([]);
  }

  private receive(notification: IncomingNotification): void {
    this.itemsState.update((items) => [{ ...notification, read: false }, ...items].slice(0, MAX_ITEMS));

    if (notification.type !== 'alert.created' && notification.type !== 'alert.summary') return;
    if (!this.auth.hasPermission(Permission.AlertsView)) return;

    this.showAlertToast(notification);
    this.alerts.refreshSummary().subscribe();
  }

  private showAlertToast(notification: IncomingNotification): void {
    const title = this.translate.instant('alerts.title');
    let message = notification.message;
    let severity = notification.severity?.toLowerCase() ?? 'info';

    if (notification.type === 'alert.summary') {
      message = this.translate.instant('alerts.toast.summary', { count: notification.count ?? 0 });
      severity = 'warning';
    } else if (notification.code) {
      message = alertMessage(
        this.translate,
        notification.code,
        notification.params ?? {},
        this.language.current(),
        (value) => this.privacy.mask(value),
      );
    }

    const toast = this.pickToast(severity)(message, title, {
      timeOut: 8000,
      extendedTimeOut: 3000,
    }) as ActiveToast<unknown>;
    toast.onTap.subscribe(() => void this.router.navigate(['/alerts']));
  }

  private pickToast(severity: string) {
    if (severity === 'critical') return this.toastr.error.bind(this.toastr);
    if (severity === 'warning') return this.toastr.warning.bind(this.toastr);
    return this.toastr.info.bind(this.toastr);
  }
}