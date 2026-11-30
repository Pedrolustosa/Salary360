import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { formatMoney } from '../../../../core/format/money';
import { LanguageService } from '../../../../core/i18n/language.service';
import { BarChart } from '../../../../shared/bar-chart/bar-chart';
import { BarChartDataset } from '../../../../shared/bar-chart/interfaces/bar-chart-dataset.interface';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { competenceLabel } from '../../../../shared/utils/competence-label';
import { DashboardCashFlow } from '../../interfaces/dashboard-cash-flow.interface';

@Component({
  selector: 'app-dashboard-cash-flow-card',
  imports: [TranslatePipe, BarChart, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-cash-flow-card.html',
  styleUrl: './dashboard-cash-flow-card.scss',
})
export class DashboardCashFlowCard {
  private readonly language = inject(LanguageService);
  private readonly translate = inject(TranslateService);

  readonly loading = input(false);
  readonly error = input(false);
  readonly cashFlow = input<DashboardCashFlow | null>(null);

  readonly retry = output<void>();

  protected readonly labels = computed(() =>
    (this.cashFlow()?.points ?? []).map((p) => competenceLabel(p.year, p.month, this.language.current()).slice(0, 3)),
  );

  protected readonly datasets = computed<BarChartDataset[]>(() => {
    const points = this.cashFlow()?.points ?? [];
    return [
      {
        label: this.translate.instant('dashboard.cashFlow.net'),
        data: points.map((p) => p.netAmount),
        color: '#059669',
      },
      {
        label: this.translate.instant('dashboard.cashFlow.expenses'),
        data: points.map((p) => p.expensesTotal),
        color: '#f43f5e',
      },
      {
        label: this.translate.instant('dashboard.cashFlow.free'),
        data: points.map((p) => p.freeAmount),
        color: '#8b5cf6',
      },
    ];
  });

  protected readonly empty = computed(() => (this.cashFlow()?.points.length ?? 0) === 0);

  protected readonly yFormatter = (value: number): string =>
    formatMoney(value, this.language.current()) || String(value);
}