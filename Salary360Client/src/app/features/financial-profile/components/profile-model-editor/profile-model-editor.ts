import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { FieldError } from '../../../../shared/field-error/field-error';
import { SegmentedControl } from '../../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../../shared/segmented-control/interfaces/segmented-option.interface';

@Component({
  selector: 'app-profile-model-editor',
  imports: [ReactiveFormsModule, TranslatePipe, SegmentedControl, FieldError],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-model-editor.html',
  styleUrl: './profile-model-editor.scss',
})
export class ProfileModelEditor {
  readonly form = input.required<FormGroup>();
  readonly sum = input.required<number>();
  readonly sumValid = input.required<boolean>();
  readonly custom = input.required<boolean>();

  protected readonly models: SegmentedOption[] = [
    { value: 'FiftyThirtyTwenty', labelKey: 'financialProfile.model.fifty' },
    { value: 'Custom', labelKey: 'financialProfile.model.custom' },
  ];
}
