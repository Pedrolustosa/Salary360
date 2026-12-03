import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { FieldError } from '../../../../shared/field-error/field-error';
import { SegmentedControl } from '../../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../../shared/select/select';
import { SelectOption } from '../../../../shared/select/interfaces/select-option.interface';
import { ToggleSwitch } from '../../../../shared/toggle-switch/toggle-switch';

@Component({
  selector: 'app-profile-preferences-form',
  imports: [ReactiveFormsModule, TranslatePipe, Select, SegmentedControl, ToggleSwitch, FieldError],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-preferences-form.html',
  styleUrl: './profile-preferences-form.scss',
})
export class ProfilePreferencesForm {
  readonly form = input.required<FormGroup>();
  readonly paydayOptions = input.required<SelectOption[]>();

  protected readonly windows: SegmentedOption[] = [
    { value: '3', labelKey: 'financialProfile.preferences.months3' },
    { value: '6', labelKey: 'financialProfile.preferences.months6' },
    { value: '12', labelKey: 'financialProfile.preferences.months12' },
  ];

  protected notesLength(): number {
    return String(this.form().controls['notes'].value ?? '').length;
  }
}
