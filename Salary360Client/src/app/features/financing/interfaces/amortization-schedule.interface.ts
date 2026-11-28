import { AmortizationScheduleRow } from './amortization-schedule-row.interface';

export interface AmortizationSchedule {
  schedule: AmortizationScheduleRow[];
  baselineSchedule: AmortizationScheduleRow[] | null;
  totalInterest: number;
  totalInsurance: number;
  totalFees: number;
  totalPaid: number;
  interestSaved: number | null;
}
