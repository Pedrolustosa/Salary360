import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { Icon } from '../../../../shared/icon';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { ProfileIndicators } from '../../../financial-profile/interfaces/profile-indicators.interface';
import { FinancialProfileService } from '../../../financial-profile/services/financial-profile.service';

@Component({
  selector: 'app-dashboard-profile-goals-card',
  imports: [TranslatePipe, RouterLink, Icon, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-profile-goals-card.html',
  styleUrl: './dashboard-profile-goals-card.scss',
})
export class DashboardProfileGoalsCard implements OnInit {
  private readonly api = inject(FinancialProfileService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly indicators = signal<ProfileIndicators | null>(null);

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.error.set(false);
    this.api.indicators().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (value) => {
        this.indicators.set(value);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  protected text(status: string | null, state: string): string {
    if (state === 'InsufficientData') return 'financialProfile.states.insufficientData';
    return status ? `financialProfile.status.${status}` : 'financialProfile.states.insufficientData';
  }
}
