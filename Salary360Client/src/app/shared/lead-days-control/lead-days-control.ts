import { ChangeDetectionStrategy, Component, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
@Component({
  selector: 'app-lead-days-control',
  imports: [],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './lead-days-control.html',
  styleUrl: './lead-days-control.scss',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => LeadDaysControl), multi: true }],
})
export class LeadDaysControl implements ControlValueAccessor {
  readonly min = input(1);
  readonly max = input(15);
  readonly disabled = input(false);

  protected readonly value = signal(3);
  protected readonly formDisabled = signal(false);

  private onChange: (value: number) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: number | null): void {
    this.value.set(this.clamp(value ?? this.min()));
  }

  registerOnChange(fn: (value: number) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.formDisabled.set(isDisabled);
  }

  protected decrement(): void {
    if (this.formDisabled() || this.disabled()) return;
    const next = this.clamp(this.value() - 1);
    this.commit(next);
  }

  protected increment(): void {
    if (this.formDisabled() || this.disabled()) return;
    const next = this.clamp(this.value() + 1);
    this.commit(next);
  }

  private commit(next: number): void {
    this.value.set(next);
    this.onChange(next);
    this.onTouched();
  }

  private clamp(value: number): number {
    return Math.min(this.max(), Math.max(this.min(), value));
  }
}