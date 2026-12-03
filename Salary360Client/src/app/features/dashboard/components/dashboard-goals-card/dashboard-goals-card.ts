import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Icon } from '../../../../shared/icon';
import { ProgressBar } from '../../../../shared/progress-bar/progress-bar';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { categoryColorClasses } from '../../../../shared/utils/category-color-classes';
import { categoryIconName } from '../../../../shared/utils/category-icon-name';
import { DashboardGoals } from '../../interfaces/dashboard-goals.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-goals-card',
  imports: [RouterLink, TranslatePipe, Icon, ProgressBar, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-goals-card.html',
  styleUrl: './dashboard-goals-card.scss',
})
export class DashboardGoalsCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardGoals | null>(null);

  readonly retry = output<void>();

  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;

  protected money(value: number): string {
    return this.privacy.mask(value) || '—';
  }

  protected progress(value: number): number {
    if (!Number.isFinite(value)) return 0;
    const percent = value <= 1 ? value * 100 : value;
    return Math.min(100, Math.max(0, percent));
  }
}