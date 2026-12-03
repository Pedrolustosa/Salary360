import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { formatPercent } from '../../../../core/format/percent';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Icon } from '../../../../shared/icon';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { competenceLabel } from '../../../../shared/utils/competence-label';
import { AttentionSeverity } from '../../enums/attention-severity.enum';
import { AttentionItem } from '../../interfaces/attention-item.interface';
import { DashboardAttention } from '../../interfaces/dashboard-attention.interface';
import { attentionModuleRoute } from '../../utils/attention-module-route';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-dashboard-attention-card',
  imports: [RouterLink, TranslatePipe, Icon, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-attention-card.html',
  styleUrl: './dashboard-attention-card.scss',
})
export class DashboardAttentionCard {
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly data = input<DashboardAttention | null>(null);
  readonly competenceYear = input(0);
  readonly competenceMonth = input(0);

  readonly retry = output<void>();

  protected readonly AttentionSeverity = AttentionSeverity;

  protected readonly items = computed(() => [...(this.data()?.items ?? [])].sort((a, b) => a.order - b.order));

  protected message(item: AttentionItem): string {
    const key = `dashboard.attention.codes.${item.code}`;
    const params = this.formatParams(item.params);
    return this.translate.instant(key, params);
  }

  protected route(item: AttentionItem): string | null {
    return attentionModuleRoute(item.module);
  }

  protected severityClass(severity: AttentionSeverity): string {
    if (severity === AttentionSeverity.Critical) {
      return 'border-rose-200 bg-rose-50 text-rose-900 dark:border-rose-900/50 dark:bg-rose-950/40 dark:text-rose-100';
    }
    if (severity === AttentionSeverity.Warning) {
      return 'border-amber-200 bg-amber-50 text-amber-900 dark:border-amber-900/50 dark:bg-amber-950/40 dark:text-amber-100';
    }
    return 'border-sky-200 bg-sky-50 text-sky-900 dark:border-sky-900/50 dark:bg-sky-950/40 dark:text-sky-100';
  }

  private formatParams(params: Record<string, unknown>): Record<string, string | number> {
    const locale = this.language.current();
    const result: Record<string, string | number> = {};
    for (const [key, value] of Object.entries(params)) {
      if (typeof value === 'number') {
        if (key === 'amount' || key === 'total' || key === 'net' || key === 'pending' || key === 'planned') {
          result[key] = this.privacy.mask(value) || String(value);
        } else if (key === 'percent') {
          result[key] = formatPercent(value, locale);
        } else if (key === 'month' && typeof params['year'] === 'number') {
          result[key] = competenceLabel(params['year'] as number, value, locale);
        } else {
          result[key] = value;
        }
      } else if (typeof value === 'string') {
        result[key] = value;
      }
    }
    if (typeof params['year'] === 'number' && typeof params['month'] === 'number' && !result['month']) {
      result['month'] = competenceLabel(params['year'] as number, params['month'] as number, locale);
    }
    return result;
  }
}