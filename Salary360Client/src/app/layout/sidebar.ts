import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { environment } from '../../environments/environment';
import { Permission } from '../core/auth/enums/permission.enum';
import { AuthService } from '../core/auth/auth.service';
import { AlertService } from '../features/alerts/services/alert.service';
import { NavItem } from './interfaces/nav-item.interface';
import { Icon } from '../shared/icon';

const NAV_ITEMS: readonly NavItem[] = [
  { labelKey: 'nav.home', route: '/', icon: 'home', exact: true },
  { labelKey: 'nav.alerts', route: '/alerts', icon: 'bell-alert', exact: false, permission: Permission.AlertsView },
  { labelKey: 'nav.salaries', route: '/salaries', icon: 'banknotes', exact: false, permission: Permission.SalariesView },
  { labelKey: 'nav.expenses', route: '/expenses', icon: 'receipt-percent', exact: false, permission: Permission.ExpensesView },
  { labelKey: 'nav.allocations', route: '/allocations', icon: 'squares-2x2', exact: false, permission: Permission.AllocationsView },
  { labelKey: 'nav.goals', route: '/goals', icon: 'flag', exact: false, permission: Permission.GoalsView },
  {
    labelKey: 'nav.investments',
    route: '/investments',
    icon: 'arrow-trending-up',
    exact: false,
    permission: Permission.InvestmentsView,
  },
  {
    labelKey: 'nav.financing',
    route: '/financing',
    icon: 'building-library',
    exact: false,
    permission: Permission.FinancingView,
  },
  { labelKey: 'nav.evolution', route: '/evolution', icon: 'chart-bar', exact: false, permission: Permission.SalariesView },
  {
    labelKey: 'nav.salaryIntelligence',
    route: '/salary-intelligence',
    icon: 'sparkles',
    exact: false,
    permission: Permission.SalariesView,
  },
  { labelKey: 'nav.profile', route: '/profile', icon: 'user-circle', exact: false, permission: Permission.ProfileView },
  {
    labelKey: 'nav.financialProfile',
    route: '/financial-profile',
    icon: 'adjustments',
    exact: false,
    permission: Permission.FinancialProfileView,
  },
  { labelKey: 'nav.admin', route: '/admin', icon: 'shield-check', exact: false, permission: Permission.RolesView },
];
@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
})
export class Sidebar {
  private readonly auth = inject(AuthService);
  private readonly alerts = inject(AlertService);

  readonly open = input(false);
  readonly collapsed = input(false);
  readonly closed = output<void>();
  readonly collapseToggle = output<void>();

  protected readonly appName = environment.appName;
  protected readonly items = computed(() =>
    NAV_ITEMS.filter((item) => !item.permission || this.auth.hasPermission(item.permission)),
  );

  protected unreadAlerts(): number {
    return this.alerts.summary()?.unreadCount ?? 0;
  }

  protected isAlertsRoute(route: string): boolean {
    return route === '/alerts';
  }
}
