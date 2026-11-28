import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-progress-bar',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './progress-bar.html',
  styleUrl: './progress-bar.scss',
})
export class ProgressBar {
  readonly percent = input(0);
  readonly barClass = input('bg-brand-600');
  readonly ariaLabel = input('');
  readonly showLabel = input(true);

  protected readonly clamped = computed(() => {
    const value = this.percent();
    return Number.isFinite(value) ? Math.min(100, Math.max(0, value)) : 0;
  });
  protected readonly rounded = computed(() => Math.round(this.clamped()));
  protected readonly width = computed(() => `${this.clamped()}%`);
}
