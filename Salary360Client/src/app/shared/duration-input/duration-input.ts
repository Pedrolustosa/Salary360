import { ChangeDetectionStrategy, Component, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { SegmentedControl } from '../segmented-control/segmented-control';
import { SegmentedOption } from '../segmented-control/interfaces/segmented-option.interface';

type DurationMode = 'months' | 'years';

@Component({
  selector: 'app-duration-input',
  imports: [FormsModule, TranslatePipe, SegmentedControl],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './duration-input.html',
  styleUrl: './duration-input.scss',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => DurationInput), multi: true }],
})
export class DurationInput implements ControlValueAccessor {
  readonly inputId = input('duration');
  readonly ariaLabel = input('');

  protected readonly mode = signal<DurationMode>('months');
  protected readonly display = signal('');
  protected readonly disabled = signal(false);

  protected readonly modeOptions: SegmentedOption[] = [
    { value: 'months', labelKey: 'shared.duration.months' },
    { value: 'years', labelKey: 'shared.duration.years' },
  ];

  private months: number | null = null;
  private onChange: (value: number | null) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: number | null): void {
    this.months = value;
    this.refreshDisplay();
  }

  registerOnChange(fn: (value: number | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  protected onModeChange(mode: string): void {
    this.mode.set(mode as DurationMode);
    this.refreshDisplay();
  }

  protected onInput(event: Event): void {
    const element = event.target as HTMLInputElement;
    const cleaned = element.value.replace(/\D/g, '');
    if (!cleaned) {
      this.months = null;
      this.display.set('');
      this.onChange(null);
      return;
    }

    const numeric = Number(cleaned);
    if (!Number.isFinite(numeric) || numeric < 0) return;

    if (this.mode() === 'years') {
      this.months = Math.min(Math.floor(numeric) * 12, 480);
      this.display.set(String(Math.floor(this.months / 12)));
    } else {
      this.months = Math.min(Math.floor(numeric), 480);
      this.display.set(String(this.months));
    }

    element.value = this.display();
    this.onChange(this.months);
  }

  protected onBlur(): void {
    this.onTouched();
  }

  private refreshDisplay(): void {
    if (this.months === null || this.months === undefined) {
      this.display.set('');
      return;
    }

    if (this.mode() === 'years') {
      this.display.set(String(Math.floor(this.months / 12)));
      return;
    }

    this.display.set(String(this.months));
  }
}
