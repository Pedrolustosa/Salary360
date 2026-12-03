import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { formatPercent } from '../../../../core/format/percent';
import { LanguageService } from '../../../../core/i18n/language.service';
import { DoughnutChart } from '../../../../shared/doughnut-chart';
import { Icon } from '../../../../shared/icon';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { categoryColorClasses } from '../../../../shared/utils/category-color-classes';
import { categoryIconName } from '../../../../shared/utils/category-icon-name';
import { DashboardExpensesByCategory } from '../../interfaces/dashboard-expenses-by-category.interface';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-categories-card',
  imports: [RouterLink, TranslatePipe, DoughnutChart, Icon, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-categories-card.html',
  styleUrl: './dashboard-categories-card.scss',
})
export class DashboardCategoriesCard {
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardExpensesByCategory | null>(null);
  readonly canCreate = input(false);

  readonly retry = output<void>();

  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;

  protected readonly slices = computed(() => this.data()?.slices ?? []);
  protected readonly empty = computed(() => this.slices().length === 0);
  protected readonly labels = computed(() =>
    this.slices().map((s) => s.name ?? this.translate.instant('dashboard.categories.other')),
  );
  protected readonly values = computed(() => this.slices().map((s) => s.total));

  protected money(value: number): string {
    return this.privacy.mask(value) || '—';
  }

  protected percent(value: number): string {
    return formatPercent(value, this.language.current());
  }
}