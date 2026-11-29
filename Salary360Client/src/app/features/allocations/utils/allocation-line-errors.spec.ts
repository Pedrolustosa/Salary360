import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup } from '@angular/forms';
import { SERVER_ERROR_KEY } from '../../../core/forms/server-errors';
import { AllocationLineGroup } from '../types/allocation-line-group.type';
import { applyAllocationLineErrors } from './allocation-line-errors';

function group(): AllocationLineGroup {
  return new FormGroup({
    name: new FormControl('', { nonNullable: true }),
    amount: new FormControl<number | null>(null),
    goalId: new FormControl('', { nonNullable: true }),
    goalName: new FormControl<string | null>(null),
    investmentId: new FormControl('', { nonNullable: true }),
    investmentName: new FormControl<string | null>(null),
  });
}

describe('applyAllocationLineErrors', () => {
  it('should map indexed line errors onto the matching rows', () => {
    const groups = [group(), group()];
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { 'lines[1].name': ['required'], 'lines[0].amount': ['must_be_positive'], 'lines[1]': ['link_requires_reserve'] } },
    });

    expect(applyAllocationLineErrors(groups, error)).toBe(true);
    expect(groups[1].controls.name.errors?.[SERVER_ERROR_KEY]).toBe('required');
    expect(groups[0].controls.amount.errors?.[SERVER_ERROR_KEY]).toBe('must_be_positive');
    expect(groups[1].controls.goalId.errors?.[SERVER_ERROR_KEY]).toBe('link_requires_reserve');
  });

  it('should map investment link errors onto investmentId', () => {
    const groups = [group()];
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { 'lines[0]': ['link_requires_investment'] } },
    });

    expect(applyAllocationLineErrors(groups, error)).toBe(true);
    expect(groups[0].controls.investmentId.errors?.[SERVER_ERROR_KEY]).toBe('link_requires_investment');
  });

  it('should ignore unrelated errors', () => {
    const error = new HttpErrorResponse({ status: 400, error: { errors: { lines: ['too_many_lines'] } } });
    expect(applyAllocationLineErrors([group()], error)).toBe(false);
  });
});