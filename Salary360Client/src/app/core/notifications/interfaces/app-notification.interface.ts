export interface AppNotification {
  id: string;
  type: string;
  title: string;
  message: string;
  createdAtUtc: string;
  read: boolean;
  alertId?: string | null;
  code?: string | null;
  severity?: string | null;
  params?: Record<string, unknown> | null;
  count?: number | null;
}