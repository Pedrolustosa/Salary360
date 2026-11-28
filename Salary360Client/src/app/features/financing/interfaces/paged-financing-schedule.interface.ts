import { AmortizationScheduleRow } from './amortization-schedule-row.interface';

export interface PagedFinancingSchedule {
  items: AmortizationScheduleRow[];
  total: number;
  page: number;
  pageSize: number;
  interestSaved: number | null;
}
