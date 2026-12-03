import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { Icon } from '../../../../shared/icon';
import { ProgressBar } from '../../../../shared/progress-bar/progress-bar';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { StatCard } from '../../../../shared/stat-card/stat-card';
import { StatTone } from '../../../../shared/stat-card/enums/stat-tone.enum';
import { TargetStatus } from '../../enums/target-status';
import { ProfileIndicators } from '../../interfaces/profile-indicators.interface';

@Component({
  selector: 'app-profile-indicators',
  imports: [TranslatePipe, StatCard, ProgressBar, Skeleton, Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-indicators.html',
  styleUrl: './profile-indicators.scss',
})
export class ProfileIndicatorsCard {
  readonly indicators = input<ProfileIndicators | null>(null);
  readonly loading = input(false);
  readonly error = input(false);
  readonly retry = output<void>();

  protected readonly tone = StatTone;

  protected statusIcon(status: TargetStatus | null): 'check-circle' | 'exclamation-triangle' | 'information-circle' {
    if (status === 'OnTarget' || status === 'WithinTarget') return 'check-circle';
    if (status === 'Below' || status === 'Under' || status === 'Over') return 'exclamation-triangle';
    return 'information-circle';
  }

  protected toneFor(status: TargetStatus | null): StatTone {
    if (status === 'OnTarget' || status === 'WithinTarget' || status === 'Above') return StatTone.Emerald;
    if (status === 'Below' || status === 'Under' || status === 'Over') return StatTone.Rose;
    return StatTone.Slate;
  }
}
