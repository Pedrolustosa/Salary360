import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { AllocationBar } from '../../../../shared/allocation-bar/allocation-bar';
import { Icon } from '../../../../shared/icon';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { AllocationSituation } from '../../enums/allocation-situation.enum';
import { DashboardAllocationTotals } from '../../interfaces/dashboard-allocation-totals.interface';
import { DashboardSummary } from '../../interfaces/dashboard-summary.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-allocation-card',
  imports: [RouterLink, TranslatePipe, AllocationBar, Icon, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-allocation-card.html',
  styleUrl: './dashboard-allocation-card.scss',
})
export class DashboardAllocationCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly totals = input<DashboardAllocationTotals | null>(null);
  readonly summary = input<DashboardSummary | null>(null);
  readonly canManage = input(false);

  readonly retry = output<void>();

  protected readonly AllocationSituation = AllocationSituation;

  protected readonly reserve = computed(() => this.totals()?.totalReserve ?? 0);
  protected readonly investment = computed(() => this.totals()?.totalInvestment ?? 0);
  protected readonly free = computed(() => this.summary()?.freeAmount ?? 0);
  protected readonly net = computed(() => this.summary()?.netAmount ?? null);
  protected readonly situation = computed(() => this.summary()?.allocationSituation);
  protected readonly empty = computed(() => !this.totals() && !this.loading() && !this.error());

  protected money(value: number | null | undefined): string {
    return this.privacy.mask(value ?? null) || '—';
  }
}