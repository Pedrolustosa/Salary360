import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { UpcomingItemKind } from '../../enums/upcoming-item-kind.enum';
import { DashboardUpcoming } from '../../interfaces/dashboard-upcoming.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-upcoming-card',
  imports: [RouterLink, TranslatePipe, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-upcoming-card.html',
  styleUrl: './dashboard-upcoming-card.scss',
})
export class DashboardUpcomingCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardUpcoming | null>(null);

  readonly retry = output<void>();

  protected readonly UpcomingItemKind = UpcomingItemKind;

  protected money(value: number): string {
    return this.privacy.mask(value) || '—';
  }

  protected dueLabel(year: number | null, month: number | null, day: number | null): string {
    if (year === null || month === null) return '—';
    const date = new Date(year, month - 1, day ?? 1);
    return new Intl.DateTimeFormat(this.language.current(), { day: 'numeric', month: 'short' }).format(date);
  }
}