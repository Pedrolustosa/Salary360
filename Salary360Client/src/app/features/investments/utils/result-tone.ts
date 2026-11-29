import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';

export function resultTone(value: number | null | undefined): StatTone {
  if (value === null || value === undefined) return StatTone.Slate;
  return value < 0 ? StatTone.Rose : StatTone.Emerald;
}

export function resultTextClass(value: number | null | undefined): string {
  if (value === null || value === undefined || value === 0) return '';
  return value < 0 ? 'text-rose-600 dark:text-rose-400' : 'text-emerald-600 dark:text-emerald-400';
}