import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { PrivacyModeService } from '../../../../core/privacy/privacy-mode.service';
import { Icon } from '../../../../shared/icon';
import { alertRoute } from '../../constants/alert-routes';
import { AlertStatus } from '../../enums/alert-status.enum';
import { Alert } from '../../interfaces/alert.interface';
import {
  alertSeverityBorderClass,
  alertSeverityIcon,
  alertSeverityIconClass,
} from '../../utils/alert-severity-styles';
import { alertMessage } from '../../utils/format-alert-message';
import { formatRelativeUtc } from '../../utils/format-relative-utc';
import { SnoozeMenu } from '../snooze-menu/snooze-menu';

@Component({
  selector: 'app-alert-item',
  imports: [TranslatePipe, Icon, SnoozeMenu],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alert-item.html',
  styleUrl: './alert-item.scss',
})
export class AlertItem {
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);

  readonly alert = input.required<Alert>();
  readonly canUpdate = input(false);
  readonly listStatus = input<AlertStatus>(AlertStatus.Active);

  readonly go = output<string>();
  readonly dismiss = output<void>();
  readonly restore = output<void>();
  readonly snooze = output<number>();
  readonly markRead = output<void>();

  protected readonly AlertStatus = AlertStatus;

  protected readonly message = computed(() => {
    this.language.current();
    return alertMessage(this.translate, this.alert().code, this.alert().params, this.language.current(), (value) => this.privacy.mask(value));
  });

  protected readonly route = computed(() => alertRoute(this.alert()));
  protected readonly relativeDate = computed(() => formatRelativeUtc(this.alert().updatedAtUtc, this.language.current()));
  protected readonly borderClass = computed(() => alertSeverityBorderClass(this.alert().severity));
  protected readonly iconClass = computed(() => alertSeverityIconClass(this.alert().severity));
  protected readonly iconName = computed(() => alertSeverityIcon(this.alert().severity));

  protected readonly showSnooze = computed(
    () => this.canUpdate() && this.listStatus() === AlertStatus.Active && !this.alert().resolvedAtUtc,
  );
  protected readonly showDismiss = computed(
    () => this.canUpdate() && this.listStatus() === AlertStatus.Active && !this.alert().resolvedAtUtc,
  );
  protected readonly showRestore = computed(
    () => this.canUpdate() && this.listStatus() === AlertStatus.Dismissed,
  );
  protected readonly showGo = computed(() => !!this.route() && this.listStatus() !== AlertStatus.Resolved);

  protected onGo(): void {
    const link = this.route();
    if (!link) return;
    if (this.alert().isUnread) this.markRead.emit();
    this.go.emit(link);
  }
}