import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { formatPercent } from '../../../../core/format/percent';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { DashboardSummary } from '../../interfaces/dashboard-summary.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-kpis',
  imports: [TranslatePipe, StatCard, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-kpis.html',
  styleUrl: './dashboard-kpis.scss',
})
export class DashboardKpis {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly summary = input<DashboardSummary | null>(null);
  readonly showExpenses = input(true);
  readonly showFinancing = input(true);

  readonly retry = output<void>();

  protected readonly StatTone = StatTone;

  protected readonly net = computed(() => this.money(this.summary()?.netAmount));
  protected readonly expenses = computed(() => this.money(this.summary()?.expensesTotal));
  protected readonly free = computed(() => this.money(this.summary()?.freeAmount));
  protected readonly installments = computed(() => this.money(this.summary()?.monthInstallmentsTotal));
  protected readonly committed = computed(() => formatPercent(this.summary()?.committedPercent ?? null, this.language.current()));

  private money(value: number | null | undefined): string {
    const text = this.privacy.mask(value ?? null);
    return text || '—';
  }
}