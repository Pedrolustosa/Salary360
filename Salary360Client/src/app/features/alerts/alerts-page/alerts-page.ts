import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ActiveToast, ToastrService } from 'ngx-toastr';
import { Subject, catchError, combineLatest, debounceTime, merge, of, switchMap, tap } from 'rxjs';
import { apiErrorCode, apiRetryAfterSeconds } from '../../../core/api/api-error';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { CanDeactivateComponent } from '../../../core/forms/interfaces/can-deactivate-component.interface';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { AlertPreferencesForm } from '../components/alert-preferences-form/alert-preferences-form';
import { AlertList } from '../components/alert-list/alert-list';
import { AlertsFilters } from '../components/alerts-filters/alerts-filters';
import { AlertsSummaryPanel } from '../components/alerts-summary/alerts-summary';
import { AlertCategory } from '../enums/alert-category.enum';
import { AlertSeverity } from '../enums/alert-severity.enum';
import { AlertStatus } from '../enums/alert-status.enum';
import { AlertTab } from '../enums/alert-tab.enum';
import { Alert } from '../interfaces/alert.interface';
import { AlertPreferences } from '../interfaces/alert-preferences.interface';
import { AlertsSummary } from '../interfaces/alerts-summary.interface';
import { AlertService } from '../services/alert.service';
import { ALERT_CATEGORY_ORDER } from '../utils/alert-category-flags';
import { alertMessage } from '../utils/format-alert-message';
import { LanguageService } from '../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-alerts-page',
  imports: [
    TranslatePipe,
    AlertsSummaryPanel,
    AlertsFilters,
    AlertList,
    AlertPreferencesForm,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alerts-page.html',
  styleUrl: './alerts-page.scss',
})
export class AlertsPage implements CanDeactivateComponent {
  @ViewChild(AlertPreferencesForm) private preferencesForm?: AlertPreferencesForm;

  private readonly alerts = inject(AlertService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private evaluateTimer: ReturnType<typeof setInterval> | null = null;

  protected readonly AlertTab = AlertTab;

  protected readonly activeTab = signal(AlertTab.Alerts);
  protected readonly listStatus = signal<AlertStatus>(AlertStatus.Active);
  protected readonly categoryFilter = signal('');
  protected readonly severityFilter = signal('');
  protected readonly unreadOnly = signal(false);
  protected readonly page = signal(1);
  protected readonly pageSize = 20;

  protected readonly items = signal<Alert[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly listLoading = signal(true);
  protected readonly listError = signal(false);

  protected readonly summary = signal<AlertsSummary | null>(null);
  protected readonly summaryLoading = signal(true);
  protected readonly summaryError = signal(false);

  protected readonly preferences = signal<AlertPreferences | null>(null);
  protected readonly preferencesLoading = signal(false);
  protected readonly preferencesError = signal(false);

  protected readonly evaluating = signal(false);
  protected readonly evaluateBlockedSeconds = signal(0);

  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.AlertsUpdate));
  protected readonly emptyMessageKey = computed(() =>
    this.listStatus() === AlertStatus.Active && !this.categoryFilter() && !this.severityFilter() && !this.unreadOnly()
      ? 'alerts.states.allClear'
      : 'alerts.states.empty',
  );
  protected readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  protected readonly categoryOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('alerts.filters.allCategories') },
    ...ALERT_CATEGORY_ORDER.map((category) => ({
      value: category,
      label: this.translate.instant(`alerts.category.${category}`),
    })),
  ]);

  protected readonly severityOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('alerts.filters.allSeverities') },
    { value: AlertSeverity.Info, label: this.translate.instant('alerts.severity.Info') },
    { value: AlertSeverity.Warning, label: this.translate.instant('alerts.severity.Warning') },
    { value: AlertSeverity.Critical, label: this.translate.instant('alerts.severity.Critical') },
  ]);

  constructor() {
    this.bindSummary();
    this.bindList();
  }

  canDeactivate(): boolean {
    if (this.activeTab() !== AlertTab.Preferences || !this.preferencesForm) return true;
    return this.preferencesForm.canDeactivate();
  }

  protected setTab(tab: AlertTab): void {
    this.activeTab.set(tab);
    if (tab === AlertTab.Preferences && !this.preferences() && !this.preferencesLoading()) this.loadPreferences();
  }

  protected onStatusChange(status: AlertStatus): void {
    this.listStatus.set(status);
    this.page.set(1);
  }

  protected onCategoryChange(value: string): void {
    this.categoryFilter.set(value);
    this.page.set(1);
  }

  protected onSeverityChange(value: string): void {
    this.severityFilter.set(value);
    this.page.set(1);
  }

  protected onUnreadOnlyChange(value: boolean): void {
    this.unreadOnly.set(value);
    this.page.set(1);
  }

  protected previousPage(): void {
    if (this.page() <= 1) return;
    this.page.update((value) => value - 1);
  }

  protected nextPage(): void {
    if (this.page() >= this.totalPages()) return;
    this.page.update((value) => value + 1);
  }

  protected retrySummary(): void {
    this.reload$.next();
  }

  protected retryList(): void {
    this.reload$.next();
  }

  protected retryPreferences(): void {
    this.loadPreferences();
  }

  protected markAllRead(): void {
    this.alerts
      .markAllRead()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toastr.success(this.translate.instant('alerts.toast.allRead'));
          this.reload$.next();
        },
      });
  }

  protected evaluateNow(): void {
    if (this.evaluating() || this.evaluateBlockedSeconds() > 0) return;
    this.evaluating.set(true);
    this.alerts
      .evaluate()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.evaluating.set(false);
          this.toastr.success(
            this.translate.instant('alerts.toast.evaluated', {
              created: result.created,
              updated: result.updated,
              resolved: result.resolved,
            }),
          );
          this.reload$.next();
        },
        error: (error: unknown) => {
          this.evaluating.set(false);
          const code = apiErrorCode(error);
          if (code === 'evaluate_too_soon' || code === 'too_many_requests') {
            const seconds = apiRetryAfterSeconds(error);
            if (seconds !== null) this.startEvaluateCountdown(seconds);
          }
        },
      });
  }

  protected goTo(link: string): void {
    void this.router.navigateByUrl(link);
  }

  protected dismiss(alert: Alert): void {
    const message = alertMessage(this.translate, alert.code, alert.params, this.language.current(), (value) => this.privacy.mask(value));
    this.alerts
      .dismiss(alert.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          const toast = this.toastr.info(this.translate.instant('alerts.toast.dismissedTap'), message, {
            timeOut: 8000,
            extendedTimeOut: 3000,
          }) as ActiveToast<unknown>;
          toast.onTap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
            this.alerts
              .restore(alert.id)
              .pipe(takeUntilDestroyed(this.destroyRef))
              .subscribe({
                next: () => {
                  this.toastr.success(this.translate.instant('alerts.toast.restored'));
                  this.reload$.next();
                },
              });
          });
          this.reload$.next();
        },
      });
  }

  protected restore(alert: Alert): void {
    this.alerts
      .restore(alert.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toastr.success(this.translate.instant('alerts.toast.restored'));
          this.reload$.next();
        },
      });
  }

  protected snooze(event: { alert: Alert; days: number }): void {
    this.alerts
      .snooze(event.alert.id, event.days)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toastr.success(this.translate.instant('alerts.toast.snoozed', { days: event.days }));
          this.reload$.next();
        },
      });
  }

  protected markRead(alert: Alert): void {
    this.alerts
      .markRead(alert.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({ next: () => this.reload$.next() });
  }

  protected onPreferencesSaved(prefs: AlertPreferences): void {
    this.preferences.set(prefs);
  }

  private bindSummary(): void {
    merge(of(undefined), this.reload$, this.alerts.changed$)
      .pipe(
        debounceTime(150),
        tap(() => {
          this.summaryLoading.set(true);
          this.summaryError.set(false);
        }),
        switchMap(() =>
          this.alerts.refreshSummary().pipe(
            tap((data) => {
              this.summary.set(data);
              this.summaryLoading.set(false);
            }),
            catchError(() => {
              this.summary.set(null);
              this.summaryLoading.set(false);
              this.summaryError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private bindList(): void {
    combineLatest([
      merge(of(undefined), this.reload$, this.alerts.changed$),
      toObservable(this.listStatus),
      toObservable(this.categoryFilter),
      toObservable(this.severityFilter),
      toObservable(this.unreadOnly),
      toObservable(this.page),
    ])
      .pipe(
        debounceTime(150),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(([, status, category, severity, unreadOnly, page]) =>
          this.alerts
            .list({
              status,
              category: (category || null) as AlertCategory | null,
              severity: (severity || null) as AlertSeverity | null,
              unreadOnly,
              page,
              pageSize: this.pageSize,
            })
            .pipe(
              tap((data) => {
                this.items.set(data.items);
                this.totalCount.set(data.total);
                this.listLoading.set(false);
              }),
              catchError(() => {
                this.items.set([]);
                this.totalCount.set(0);
                this.listLoading.set(false);
                this.listError.set(true);
                return of(null);
              }),
            ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private loadPreferences(): void {
    this.preferencesLoading.set(true);
    this.preferencesError.set(false);
    this.alerts
      .getPreferences()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (prefs) => {
          this.preferences.set(prefs);
          this.preferencesLoading.set(false);
        },
        error: () => {
          this.preferences.set(null);
          this.preferencesLoading.set(false);
          this.preferencesError.set(true);
        },
      });
  }

  private startEvaluateCountdown(seconds: number): void {
    this.stopEvaluateCountdown();
    this.evaluateBlockedSeconds.set(Math.ceil(seconds));
    this.evaluateTimer = setInterval(() => {
      const remaining = this.evaluateBlockedSeconds() - 1;
      this.evaluateBlockedSeconds.set(Math.max(0, remaining));
      if (remaining <= 0) this.stopEvaluateCountdown();
    }, 1000);
  }

  private stopEvaluateCountdown(): void {
    if (this.evaluateTimer !== null) {
      clearInterval(this.evaluateTimer);
      this.evaluateTimer = null;
    }
  }
}