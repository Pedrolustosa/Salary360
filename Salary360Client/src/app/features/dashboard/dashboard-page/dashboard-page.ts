import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { map } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { TabItem } from '../../../shared/tabs/interfaces/tab-item.interface';
import { Tabs } from '../../../shared/tabs/tabs';
import { shiftCompetence } from '../../../shared/utils/shift-competence';
import { DashboardAdminSection } from '../components/dashboard-admin-section/dashboard-admin-section';
import { DashboardAllocationCard } from '../components/dashboard-allocation-card/dashboard-allocation-card';
import { DashboardAttentionCard } from '../components/dashboard-attention-card/dashboard-attention-card';
import { DashboardCashFlowCard } from '../components/dashboard-cash-flow-card/dashboard-cash-flow-card';
import { DashboardCategoriesCard } from '../components/dashboard-categories-card/dashboard-categories-card';
import { DashboardFinancingCard } from '../components/dashboard-financing-card/dashboard-financing-card';
import { DashboardGettingStarted } from '../components/dashboard-getting-started/dashboard-getting-started';
import { DashboardGoalsCard } from '../components/dashboard-goals-card/dashboard-goals-card';
import { DashboardHeader } from '../components/dashboard-header/dashboard-header';
import { DashboardInvestmentsCard } from '../components/dashboard-investments-card/dashboard-investments-card';
import { DashboardKpis } from '../components/dashboard-kpis/dashboard-kpis';
import { DashboardProfileGoalsCard } from '../components/dashboard-profile-goals-card/dashboard-profile-goals-card';
import { DashboardNetWorthCard } from '../components/dashboard-net-worth-card/dashboard-net-worth-card';
import { DashboardUpcomingCard } from '../components/dashboard-upcoming-card/dashboard-upcoming-card';
import { DashboardTab } from '../enums/dashboard-tab.enum';
import { DashboardPageFacade } from '../services/dashboard-page-facade';

@Component({
  selector: 'app-dashboard-page',
  imports: [
    TranslatePipe,
    Tabs,
    DashboardHeader,
    DashboardKpis,
    DashboardProfileGoalsCard,
    DashboardAllocationCard,
    DashboardCashFlowCard,
    DashboardCategoriesCard,
    DashboardUpcomingCard,
    DashboardAttentionCard,
    DashboardGoalsCard,
    DashboardFinancingCard,
    DashboardInvestmentsCard,
    DashboardNetWorthCard,
    DashboardGettingStarted,
    DashboardAdminSection,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-page.html',
  styleUrl: './dashboard-page.scss',
  providers: [DashboardPageFacade],
})
export class DashboardPage {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly facade = inject(DashboardPageFacade);

  protected readonly DashboardTab = DashboardTab;
  protected readonly activeTab = signal(DashboardTab.Month);
  protected readonly pickerValue = signal<MonthYearValue>(this.facade.competence());

  protected readonly tabItems = computed<TabItem[]>(() => {
    const items: TabItem[] = [
      { id: DashboardTab.Month, labelKey: 'dashboard.tabs.month' },
      { id: DashboardTab.Patrimony, labelKey: 'dashboard.tabs.patrimony' },
    ];
    if (this.auth.hasPermission(Permission.UsersView)) {
      items.push({ id: DashboardTab.Administration, labelKey: 'dashboard.tabs.admin' });
    }
    return items;
  });

  protected readonly canManageAllocations = computed(
    () => this.auth.hasPermission(Permission.AllocationsCreate) || this.auth.hasPermission(Permission.AllocationsUpdate),
  );
  protected readonly canViewFinancialProfile = computed(() => this.auth.hasPermission(Permission.FinancialProfileView));
  protected readonly canCreateExpense = computed(() => this.auth.hasPermission(Permission.ExpensesCreate));

  constructor() {
    const snap = this.route.snapshot.queryParamMap;
    this.applyQuery(snap.get('tab'), snap.get('year'), snap.get('month'));
    this.route.queryParamMap
      .pipe(
        map((params) => ({
          tab: params.get('tab'),
          year: params.get('year'),
          month: params.get('month'),
        })),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ tab, year, month }) => this.applyQuery(tab, year, month, true));
  }

  protected onTabChange(id: string): void {
    if (id === DashboardTab.Month || id === DashboardTab.Patrimony || id === DashboardTab.Administration) {
      this.activeTab.set(id);
      this.syncUrl();
    }
  }

  protected onCompetencePick(value: MonthYearValue): void {
    this.facade.setCompetence(value);
    this.pickerValue.set(value);
    this.syncUrl();
  }

  protected previousMonth(): void {
    const value = shiftCompetence(this.facade.competence(), -1);
    this.facade.setCompetence(value);
    this.pickerValue.set(value);
    this.syncUrl();
  }

  protected nextMonth(): void {
    const value = shiftCompetence(this.facade.competence(), 1);
    this.facade.setCompetence(value);
    this.pickerValue.set(value);
    this.syncUrl();
  }

  protected goCurrentMonth(): void {
    const now = new Date();
    const value = { year: now.getFullYear(), month: now.getMonth() + 1 };
    this.facade.setCompetence(value);
    this.pickerValue.set(value);
    this.syncUrl();
  }

  protected retry(): void {
    this.facade.reload();
  }

  private syncUrl(): void {
    const competence = this.facade.competence();
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { tab: this.activeTab(), year: competence.year, month: competence.month },
      queryParamsHandling: 'merge',
      replaceUrl: true,
    });
  }

  private applyQuery(tab: string | null, year: string | null, month: string | null, syncPicker = true): void {
    if (tab === DashboardTab.Patrimony || tab === DashboardTab.Administration || tab === DashboardTab.Month) {
      this.activeTab.set(tab);
    }
    const y = year ? Number(year) : NaN;
    const m = month ? Number(month) : NaN;
    if (Number.isFinite(y) && Number.isFinite(m) && m >= 1 && m <= 12) {
      const current = this.facade.competence();
      if (current.year !== y || current.month !== m) {
        const value = { year: y, month: m };
        this.facade.setCompetence(value);
        if (syncPicker) this.pickerValue.set(value);
      }
    }
  }
}