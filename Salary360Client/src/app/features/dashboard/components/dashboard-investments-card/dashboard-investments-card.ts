import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { formatPercent } from '../../../../core/format/percent';
import { LanguageService } from '../../../../core/i18n/language.service';
import { DoughnutChart } from '../../../../shared/doughnut-chart';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { DashboardInvestments } from '../../interfaces/dashboard-investments.interface';
import { investmentSliceColor } from '../../utils/investment-slice-color';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-investments-card',
  imports: [RouterLink, TranslatePipe, DoughnutChart, StatCard, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-investments-card.html',
  styleUrl: './dashboard-investments-card.scss',
})
export class DashboardInvestmentsCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardInvestments | null>(null);

  readonly retry = output<void>();

  protected readonly StatTone = StatTone;

  protected readonly labels = computed(() =>
    (this.data()?.byClass ?? []).map((s) => this.translate.instant('investments.type.' + s.key)),
  );
  protected readonly values = computed(() => (this.data()?.byClass ?? []).map((s) => s.value));
  protected readonly colors = computed(() => (this.data()?.byClass ?? []).map((s) => investmentSliceColor(s.key)));

  protected money(value: number | null | undefined): string {
    return this.privacy.mask(value ?? null) || '—';
  }

  protected percent(value: number | null | undefined, signed = false): string {
    return formatPercent(value ?? null, this.language.current(), signed);
  }
}