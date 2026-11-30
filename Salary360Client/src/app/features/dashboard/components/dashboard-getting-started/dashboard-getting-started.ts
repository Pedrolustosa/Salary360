import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../../../core/auth/auth.service';
import { Permission } from '../../../../core/auth/enums/permission.enum';
import { Icon } from '../../../../shared/icon';

@Component({
  selector: 'app-dashboard-getting-started',
  imports: [RouterLink, TranslatePipe, Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-getting-started.html',
  styleUrl: './dashboard-getting-started.scss',
})
export class DashboardGettingStarted {
  private readonly auth = inject(AuthService);

  readonly year = input.required<number>();
  readonly month = input.required<number>();

  protected readonly canCreateSalary = computed(() => this.auth.hasPermission(Permission.SalariesCreate));
}