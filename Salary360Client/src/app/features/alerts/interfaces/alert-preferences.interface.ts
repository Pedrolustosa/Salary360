import { AlertSeverity } from '../enums/alert-severity.enum';

export interface AlertPreferences {
  inAppEnabled: boolean;
  emailEnabled: boolean;
  minimumEmailSeverity: AlertSeverity;
  enabledCategories: number;
  dueReminderLeadDays: number;
  language: string;
}

export interface SaveAlertPreferencesRequest {
  inAppEnabled: boolean;
  emailEnabled: boolean;
  minimumEmailSeverity: AlertSeverity;
  enabledCategories: number;
  dueReminderLeadDays: number;
  language: string;
}