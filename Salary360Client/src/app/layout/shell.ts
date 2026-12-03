import { ChangeDetectionStrategy, Component, DestroyRef, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterOutlet } from '@angular/router';
import { BirthdayService } from '../core/birthday/birthday.service';
import { NotificationService } from '../core/notifications/notification.service';
import { AuthService } from '../core/auth/auth.service';
import { Permission } from '../core/auth/enums/permission.enum';
import { AlertService } from '../features/alerts/services/alert.service';
import { FinancialProfileService } from '../features/financial-profile/services/financial-profile.service';
import { BirthdayCelebration } from './birthday-celebration';
import { Navbar } from './navbar';
import { Sidebar } from './sidebar';

const STORAGE_KEY = 'salary360.sidebar.collapsed';
const DESKTOP_QUERY = '(min-width: 1024px)';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, Sidebar, Navbar, BirthdayCelebration],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
})
export class Shell implements OnInit, OnDestroy {
  private readonly notifications = inject(NotificationService);
  private readonly alerts = inject(AlertService);
  private readonly financialProfile = inject(FinancialProfileService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly birthday = inject(BirthdayService);

  protected readonly sidebarOpen = signal(false);
  protected readonly sidebarCollapsed = signal(this.restoreCollapsed());

  ngOnInit(): void {
    void this.notifications.connect();
    this.birthday.celebrateOncePerDay();
    if (this.auth.hasPermission(Permission.AlertsView)) {
      this.alerts.refreshSummary().subscribe();
    }
    if (this.auth.hasPermission(Permission.FinancialProfileView)) {
      this.financialProfile.load().pipe(takeUntilDestroyed(this.destroyRef)).subscribe();
    }
  }

  ngOnDestroy(): void {
    void this.notifications.disconnect();
    this.alerts.clearSummary();
  }

  protected toggleSidebar(): void {
    if (window.matchMedia(DESKTOP_QUERY).matches) {
      this.toggleCollapsed();
      return;
    }
    this.sidebarOpen.update((value) => !value);
  }

  protected toggleCollapsed(): void {
    const next = !this.sidebarCollapsed();
    this.sidebarCollapsed.set(next);
    try {
      localStorage.setItem(STORAGE_KEY, String(next));
    } catch {
      return;
    }
  }

  protected closeSidebar(): void {
    this.sidebarOpen.set(false);
  }

  private restoreCollapsed(): boolean {
    try {
      return localStorage.getItem(STORAGE_KEY) === 'true';
    } catch {
      return false;
    }
  }
}
