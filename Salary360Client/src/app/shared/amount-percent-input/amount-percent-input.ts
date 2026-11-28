import { ChangeDetectionStrategy, Component, effect, forwardRef, inject, input, signal } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { clampMoney, formatMoney, parseMoneyDigits, roundToEven } from '../../core/format/money';
import { LanguageService } from '../../core/i18n/language.service';
import { SegmentedControl } from '../segmented-control/segmented-control';
import { SegmentedOption } from '../segmented-control/interfaces/segmented-option.interface';

type AmountMode = 'amount' | 'percent';

@Component({
  selector: 'app-amount-percent-input',
  imports: [FormsModule, TranslatePipe, SegmentedControl],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './amount-percent-input.html',
  styleUrl: './amount-percent-input.scss',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => AmountPercentInput), multi: true }],
})
export class AmountPercentInput implements ControlValueAccessor {
  private readonly language = inject(LanguageService);

  readonly inputId = input('amountPercent');
  readonly baseValue = input(0);
  readonly placeholder = input('');
  readonly ariaLabel = input('');

  protected readonly mode = signal<AmountMode>('amount');
  protected readonly display = signal('');
  protected readonly disabled = signal(false);

  protected readonly modeOptions: SegmentedOption[] = [
    { value: 'amount', labelKey: 'shared.amountPercent.amount' },
    { value: 'percent', labelKey: 'shared.amountPercent.percent' },
  ];

  private absolute: number | null = null;
  private onChange: (value: number | null) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  constructor() {
    effect(() => {
      this.language.current();
      this.baseValue();
      this.refreshDisplay();
    });
  }

  writeValue(value: number | null): void {
    this.absolute = value;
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
    this.mode.set(mode as AmountMode);
    this.refreshDisplay();
  }

  protected onInput(event: Event): void {
    const element = event.target as HTMLInputElement;
    if (this.mode() === 'amount') {
      const parsed = parseMoneyDigits(element.value);
      this.absolute = parsed;
      this.display.set(parsed === null ? '' : formatMoney(parsed, this.language.current()));
      element.value = this.display();
      this.onChange(parsed);
      return;
    }

    const cleaned = element.value.replace(/[^\d.,]/g, '').replace(',', '.');
    if (!cleaned) {
      this.absolute = null;
      this.display.set('');
      this.onChange(null);
      return;
    }

    const percent = Number(cleaned);
    if (!Number.isFinite(percent)) return;
    const clamped = Math.min(Math.max(0, percent), 100);
    this.display.set(String(clamped));
    element.value = this.display();
    const base = this.baseValue();
    this.absolute = base > 0 ? clampMoney(roundToEven((base * clamped) / 100)) : 0;
    this.onChange(this.absolute);
  }

  protected onBlur(): void {
    this.onTouched();
  }

  private refreshDisplay(): void {
    if (this.absolute === null || this.absolute === undefined) {
      this.display.set('');
      return;
    }

    if (this.mode() === 'amount') {
      this.display.set(formatMoney(this.absolute, this.language.current()));
      return;
    }

    const base = this.baseValue();
    const percent = base > 0 ? roundToEven((this.absolute / base) * 100, 2) : 0;
    this.display.set(String(percent));
  }
}
