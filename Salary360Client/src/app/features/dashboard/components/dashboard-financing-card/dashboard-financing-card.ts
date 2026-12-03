import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { formatPercent } from '../../../../core/format/percent';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { DashboardFinancing } from '../../interfaces/dashboard-financing.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-financing-card',
  imports: [RouterLink, TranslatePipe, StatCard, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-financing-card.html',
  styleUrl: './dashboard-financing-card.scss',
})
export class DashboardFinancingCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardFinancing | null>(null);

  readonly retry = output<void>();

  protected readonly StatTone = StatTone;

  protected money(value: number | null | undefined): string {
    return this.privacy.mask(value ?? null) || '—';
  }

  protected percent(value: number | null | undefined): string {
    return formatPercent(value ?? null, this.language.current());
  }
}