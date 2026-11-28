import { ChangeDetectionStrategy, Component, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { SegmentedControl } from '../segmented-control/segmented-control';
import { SegmentedOption } from '../segmented-control/interfaces/segmented-option.interface';
import { RateInputKind, RateInputValue } from './interfaces/rate-input-value.interface';

@Component({
  selector: 'app-rate-input',
  imports: [FormsModule, TranslatePipe, SegmentedControl],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './rate-input.html',
  styleUrl: './rate-input.scss',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => RateInput), multi: true }],
})
export class RateInput implements ControlValueAccessor {
  readonly inputId = input('rate');
  readonly ariaLabel = input('');

  protected readonly kind = signal<RateInputKind>('Annual');
  protected readonly display = signal('');
  protected readonly disabled = signal(false);

  protected readonly kindOptions: SegmentedOption[] = [
    { value: 'Monthly', labelKey: 'shared.rate.monthly' },
    { value: 'Annual', labelKey: 'shared.rate.annual' },
  ];

  private percent: number | null = null;
  private onChange: (value: RateInputValue) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: RateInputValue | null): void {
    this.percent = value?.percent ?? null;
    this.kind.set(value?.kind ?? 'Annual');
    this.display.set(this.percent === null ? '' : this.formatPercent(this.percent));
  }

  registerOnChange(fn: (value: RateInputValue) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  protected onKindChange(kind: string): void {
    this.kind.set(kind as RateInputKind);
    this.emit();
  }

  protected onInput(event: Event): void {
    const element = event.target as HTMLInputElement;
    const cleaned = element.value.replace(/[^\d.,]/g, '').replace(',', '.');
    if (!cleaned) {
      this.percent = null;
      this.display.set('');
      this.emit();
      return;
    }

    const numeric = Number(cleaned);
    if (!Number.isFinite(numeric) || numeric < 0) return;
    this.percent = Math.min(numeric, 999);
    this.display.set(this.formatPercent(this.percent));
    element.value = this.display();
    this.emit();
  }

  protected onBlur(): void {
    this.onTouched();
  }

  private emit(): void {
    this.onChange({ percent: this.percent, kind: this.kind() });
  }

  private formatPercent(value: number): string {
    return String(Number(value.toFixed(4)));
  }
}
