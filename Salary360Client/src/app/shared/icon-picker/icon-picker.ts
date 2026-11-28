import { ChangeDetectionStrategy, Component, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { CategoryIcon } from '../enums/category-icon.enum';
import { CATEGORY_ICON_OPTIONS, categoryIconName } from '../utils/category-icon-name';
import { Icon } from '../icon';

@Component({
  selector: 'app-icon-picker',
  imports: [Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './icon-picker.html',
  styleUrl: './icon-picker.scss',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => IconPicker), multi: true }],
})
export class IconPicker implements ControlValueAccessor {
  readonly ariaLabel = input('');

  protected readonly icons = CATEGORY_ICON_OPTIONS;
  protected readonly iconName = categoryIconName;
  protected readonly value = signal<CategoryIcon>(CategoryIcon.EllipsisHorizontal);
  protected readonly disabled = signal(false);

  private onChange: (value: CategoryIcon) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: CategoryIcon | null): void {
    this.value.set(value ?? CategoryIcon.EllipsisHorizontal);
  }

  registerOnChange(fn: (value: CategoryIcon) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  protected select(icon: CategoryIcon): void {
    if (this.disabled()) return;
    this.value.set(icon);
    this.onChange(icon);
    this.onTouched();
  }
}
