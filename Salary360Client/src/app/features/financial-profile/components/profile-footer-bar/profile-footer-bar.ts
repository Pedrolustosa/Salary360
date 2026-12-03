import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-profile-footer-bar',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-footer-bar.html',
  styleUrl: './profile-footer-bar.scss',
})
export class ProfileFooterBar {
  readonly canUpdate = input.required<boolean>();
  readonly canSave = input.required<boolean>();
  readonly saving = input(false);
  readonly dirty = input(false);
  readonly save = output<void>();
  readonly reset = output<void>();
}
