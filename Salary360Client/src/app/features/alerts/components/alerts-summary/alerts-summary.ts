import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { AlertsSummary } from '../../interfaces/alerts-summary.interface';

@Component({
  selector: 'app-alerts-summary',
  imports: [TranslatePipe, StatCard, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alerts-summary.html',
  styleUrl: './alerts-summary.scss',
})
export class AlertsSummaryPanel {
  readonly loading = input(false);
  readonly error = input(false);
  readonly summary = input<AlertsSummary | null>(null);

  readonly retry = output<void>();

  protected readonly StatTone = StatTone;
}