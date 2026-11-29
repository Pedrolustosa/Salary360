import { FormControl, FormGroup } from '@angular/forms';

export type AllocationLineGroup = FormGroup<{
  name: FormControl<string>;
  amount: FormControl<number | null>;
  goalId: FormControl<string>;
  goalName: FormControl<string | null>;
  investmentId: FormControl<string>;
  investmentName: FormControl<string | null>;
}>;