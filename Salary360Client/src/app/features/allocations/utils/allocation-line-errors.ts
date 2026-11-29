import { apiFieldErrors } from '../../../core/api/api-error';
import { SERVER_ERROR_KEY } from '../../../core/forms/server-errors';
import { AllocationLineGroup } from '../types/allocation-line-group.type';

const LINE_ERROR = /^lines\[(\d+)\](?:\.(\w+))?$/;
const LINE_FIELDS: readonly string[] = ['name', 'amount', 'goalId', 'investmentId'];

export function applyAllocationLineErrors(groups: readonly AllocationLineGroup[], error: unknown): boolean {
  let applied = false;

  for (const [field, codes] of Object.entries(apiFieldErrors(error))) {
    const match = LINE_ERROR.exec(field);
    const code = codes[0];
    if (!match || !code) continue;

    const group = groups[Number(match[1])];
    if (!group) continue;

    const property =
      match[2] && LINE_FIELDS.includes(match[2])
        ? match[2]
        : code === 'link_requires_investment'
          ? 'investmentId'
          : 'goalId';
    const control =
      property === 'name'
        ? group.controls.name
        : property === 'amount'
          ? group.controls.amount
          : property === 'investmentId'
            ? group.controls.investmentId
            : group.controls.goalId;
    control.setErrors({ ...(control.errors ?? {}), [SERVER_ERROR_KEY]: code });
    control.markAsTouched();
    applied = true;
  }

  return applied;
}
