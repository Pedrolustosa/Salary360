import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { TabItem } from './interfaces/tab-item.interface';

@Component({
  selector: 'app-tabs',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tabs.html',
  styleUrl: './tabs.scss',
})
export class Tabs {
  readonly items = input.required<TabItem[]>();
  readonly ariaLabel = input('');
  readonly activeId = model.required<string>();

  protected select(id: string): void {
    this.activeId.set(id);
  }

  protected onKeydown(event: KeyboardEvent): void {
    const items = this.items();
    if (items.length === 0) return;
    const index = items.findIndex((item) => item.id === this.activeId());
    let next: number;
    if (event.key === 'ArrowRight' || event.key === 'ArrowDown') {
      event.preventDefault();
      next = index < 0 ? 0 : (index + 1) % items.length;
    } else if (event.key === 'ArrowLeft' || event.key === 'ArrowUp') {
      event.preventDefault();
      next = index < 0 ? items.length - 1 : (index - 1 + items.length) % items.length;
    } else if (event.key === 'Home') {
      event.preventDefault();
      next = 0;
    } else if (event.key === 'End') {
      event.preventDefault();
      next = items.length - 1;
    } else {
      return;
    }
    this.select(items[next].id);
  }
}
