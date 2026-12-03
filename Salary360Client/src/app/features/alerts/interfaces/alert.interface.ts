import { AlertCategory } from '../enums/alert-category.enum';
import { AlertSeverity } from '../enums/alert-severity.enum';
import { AlertStatus } from '../enums/alert-status.enum';

export interface Alert {
  id: string;
  code: string;
  category: AlertCategory;
  severity: AlertSeverity;
  status: AlertStatus;
  params: Record<string, unknown>;
  competenceYear: number | null;
  competenceMonth: number | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  readAtUtc: string | null;
  snoozedUntilUtc: string | null;
  dismissedAtUtc: string | null;
  resolvedAtUtc: string | null;
  isUnread: boolean;
}