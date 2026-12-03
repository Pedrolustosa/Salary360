import { AlertSeverity } from '../enums/alert-severity.enum';

export function alertSeverityBorderClass(severity: AlertSeverity): string {
  if (severity === AlertSeverity.Critical) {
    return 'border-rose-200 bg-rose-50/80 dark:border-rose-900/50 dark:bg-rose-950/30';
  }
  if (severity === AlertSeverity.Warning) {
    return 'border-amber-200 bg-amber-50/80 dark:border-amber-900/50 dark:bg-amber-950/30';
  }
  return 'border-sky-200 bg-sky-50/80 dark:border-sky-900/50 dark:bg-sky-950/30';
}

export function alertSeverityIconClass(severity: AlertSeverity): string {
  if (severity === AlertSeverity.Critical) return 'text-rose-600 dark:text-rose-400';
  if (severity === AlertSeverity.Warning) return 'text-amber-600 dark:text-amber-400';
  return 'text-sky-600 dark:text-sky-400';
}

export function alertSeverityIcon(severity: AlertSeverity): 'information-circle' | 'exclamation-triangle' | 'x-circle' {
  if (severity === AlertSeverity.Critical) return 'x-circle';
  if (severity === AlertSeverity.Warning) return 'exclamation-triangle';
  return 'information-circle';
}