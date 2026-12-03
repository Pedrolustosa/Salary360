import { ChangeDetectionStrategy, Component, ElementRef, HostListener, inject, input, output, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { Icon } from '../../../../shared/icon';

const SNOOZE_DAYS = [1, 3, 7, 30] as const;

@Component({
  selector: 'app-snooze-menu',
  imports: [TranslatePipe, Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './snooze-menu.html',
  styleUrl: './snooze-menu.scss',
})
export class SnoozeMenu {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);

  readonly disabled = input(false);

  readonly snooze = output<number>();

  protected readonly open = signal(false);
  protected readonly daysOptions = SNOOZE_DAYS;

  @HostListener('document:click', ['$event'])
  protected onDocumentClick(event: MouseEvent): void {
    if (this.open() && !this.host.nativeElement.contains(event.target as Node)) this.open.set(false);
  }

  protected toggle(): void {
    if (this.disabled()) return;
    this.open.update((value) => !value);
  }

  protected pick(days: number): void {
    this.open.set(false);
    this.snooze.emit(days);
  }
}