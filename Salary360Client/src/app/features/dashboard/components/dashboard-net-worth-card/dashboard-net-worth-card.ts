import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { DashboardFinancing } from '../../interfaces/dashboard-financing.interface';
import { DashboardGoalsOverview } from '../../interfaces/dashboard-goals-overview.interface';
import { DashboardInvestments } from '../../interfaces/dashboard-investments.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-net-worth-card',
  imports: [TranslatePipe, StatCard, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-net-worth-card.html',
  styleUrl: './dashboard-net-worth-card.scss',
})
export class DashboardNetWorthCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly investmentsLoading = input(false);
  readonly goalsLoading = input(false);
  readonly financingLoading = input(false);
  readonly investmentsError = input(false);
  readonly goalsError = input(false);
  readonly financingError = input(false);
  readonly investments = input<DashboardInvestments | null>(null);
  readonly goalsOverview = input<DashboardGoalsOverview | null>(null);
  readonly financing = input<DashboardFinancing | null>(null);
  readonly showInvestments = input(true);
  readonly showGoals = input(true);
  readonly showFinancing = input(true);

  readonly retry = output<void>();

  protected readonly StatTone = StatTone;

  protected readonly loading = computed(
    () =>
      (this.showInvestments() && this.investmentsLoading()) ||
      (this.showGoals() && this.goalsLoading()) ||
      (this.showFinancing() && this.financingLoading()),
  );

  protected readonly error = computed(
    () =>
      (this.showInvestments() && this.investmentsError()) ||
      (this.showGoals() && this.goalsError()) ||
      (this.showFinancing() && this.financingError()),
  );

  protected readonly netWorth = computed(() => {
    let total = 0;
    if (this.showInvestments() && this.investments()) {
      total += this.investments()!.totalCurrentValue;
    }
    if (this.showGoals() && this.goalsOverview()) {
      total += this.goalsOverview()!.totalSaved;
    }
    if (this.showFinancing() && this.financing()) {
      total -= this.financing()!.totalOutstandingBalance;
    }
    return total;
  });

  protected readonly estimated = computed(() => this.investments()?.isEstimatedFromCost ?? false);

  protected money(value: number): string {
    return this.privacy.mask(value) || '—';
  }
}