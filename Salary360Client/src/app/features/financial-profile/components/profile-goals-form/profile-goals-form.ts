import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { DurationInput } from '../../../../shared/duration-input/duration-input';
import { FieldError } from '../../../../shared/field-error/field-error';
import { Select } from '../../../../shared/select/select';
import { SelectOption } from '../../../../shared/select/interfaces/select-option.interface';

@Component({
  selector: 'app-profile-goals-form',
  imports: [ReactiveFormsModule, TranslatePipe, DurationInput, Select, FieldError],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-goals-form.html',
  styleUrl: './profile-goals-form.scss',
})
export class ProfileGoalsForm {
  readonly form = input.required<FormGroup>();
  readonly goalOptions = input.required<SelectOption[]>();
  readonly readonly = input(false);
}
