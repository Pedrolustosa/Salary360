import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { formatRetryAfter } from '../../../../core/api/api-error';
import { Icon } from '../../../../shared/icon';
import { SegmentedControl } from '../../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../../shared/select/select';
import { SelectOption } from '../../../../shared/select/interfaces/select-option.interface';
import { ToggleSwitch } from '../../../../shared/toggle-switch/toggle-switch';
import { AlertStatus } from '../../enums/alert-status.enum';

@Component({
  selector: 'app-alerts-filters',
  imports: [FormsModule, TranslatePipe, Icon, SegmentedControl, Select, ToggleSwitch],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alerts-filters.html',
  styleUrl: './alerts-filters.scss',
})
export class AlertsFilters {
  readonly status = input.required<AlertStatus>();
  readonly category = input('');
  readonly severity = input('');
  readonly unreadOnly = input(false);
  readonly canUpdate = input(false);
  readonly evaluating = input(false);
  readonly evaluateBlockedSeconds = input(0);

  readonly categoryOptions = input.required<SelectOption[]>();
  readonly severityOptions = input.required<SelectOption[]>();

  readonly statusChange = output<AlertStatus>();
  readonly categoryChange = output<string>();
  readonly severityChange = output<string>();
  readonly unreadOnlyChange = output<boolean>();
  readonly markAllRead = output<void>();
  readonly evaluate = output<void>();

  protected readonly statusOptions: SegmentedOption[] = [
    { value: AlertStatus.Active, labelKey: 'alerts.status.Active' },
    { value: AlertStatus.Snoozed, labelKey: 'alerts.status.Snoozed' },
    { value: AlertStatus.Dismissed, labelKey: 'alerts.status.Dismissed' },
    { value: AlertStatus.Resolved, labelKey: 'alerts.status.Resolved' },
  ];

  protected readonly evaluateCountdown = computed(() => formatRetryAfter(this.evaluateBlockedSeconds()));

  protected onStatusChange(value: string): void {
    this.statusChange.emit(value as AlertStatus);
  }
}