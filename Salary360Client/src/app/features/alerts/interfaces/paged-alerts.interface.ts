import { Alert } from './alert.interface';

export interface PagedAlerts {
  items: Alert[];
  total: number;
  page: number;
  pageSize: number;
}