import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { AlertStatus } from '../../enums/alert-status.enum';
import { Alert } from '../../interfaces/alert.interface';
import { AlertItem } from '../alert-item/alert-item';

@Component({
  selector: 'app-alert-list',
  imports: [TranslatePipe, Skeleton, AlertItem],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alert-list.html',
  styleUrl: './alert-list.scss',
})
export class AlertList {
  readonly loading = input(false);
  readonly error = input(false);
  readonly items = input<Alert[]>([]);
  readonly canUpdate = input(false);
  readonly listStatus = input<AlertStatus>(AlertStatus.Active);
  readonly page = input(1);
  readonly totalPages = input(1);
  readonly emptyMessageKey = input('alerts.states.empty');

  readonly retry = output<void>();
  readonly go = output<string>();
  readonly dismiss = output<Alert>();
  readonly restore = output<Alert>();
  readonly snooze = output<{ alert: Alert; days: number }>();
  readonly markRead = output<Alert>();
  readonly previousPage = output<void>();
  readonly nextPage = output<void>();
}