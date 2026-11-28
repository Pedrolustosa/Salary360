import { FormGroup } from '@angular/forms';
import { apiFieldErrors } from '../../../core/api/api-error';
import { SERVER_ERROR_KEY } from '../../../core/forms/server-errors';

export function applyCompetenceErrors(form: FormGroup, controlName: string, fields: readonly string[], error: unknown): boolean {
  const errors = apiFieldErrors(error);
  const control = form.get(controlName);
  if (!control) return false;
  for (const field of fields) {
    const code = errors[field]?.[0];
    if (!code) continue;
    control.setErrors({ ...(control.errors ?? {}), [SERVER_ERROR_KEY]: code });
    control.markAsTouched();
    return true;
  }
  return false;
}