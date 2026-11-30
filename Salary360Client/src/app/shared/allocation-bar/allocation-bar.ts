import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-allocation-bar',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './allocation-bar.html',
  styleUrl: './allocation-bar.scss',
})
export class AllocationBar {
  readonly reserveAmount = input(0);
  readonly investmentAmount = input(0);
  readonly freeAmount = input(0);
  readonly netAmount = input<number | null>(null);

  protected readonly total = computed(() => {
    const net = this.netAmount();
    if (net !== null && net > 0) return net;
    const sum = this.reserveAmount() + this.investmentAmount() + Math.max(0, this.freeAmount());
    return sum > 0 ? sum : 1;
  });

  protected readonly reserveWidth = computed(() => `${(this.reserveAmount() / this.total()) * 100}%`);
  protected readonly investmentWidth = computed(() => `${(this.investmentAmount() / this.total()) * 100}%`);
  protected readonly freeWidth = computed(() => {
    const free = Math.max(0, this.freeAmount());
    return `${(free / this.total()) * 100}%`;
  });

  protected readonly showFree = computed(() => this.freeAmount() > 0);
}