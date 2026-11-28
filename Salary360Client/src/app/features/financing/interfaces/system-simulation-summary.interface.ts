import { AmortizationSystem } from '../enums/amortization-system.enum';
import { AmortizationSchedule } from './amortization-schedule.interface';

export interface SystemSimulationSummary {
  system: AmortizationSystem;
  financedAmount: number;
  upfrontCosts: number;
  firstInstallment: number;
  lastInstallment: number;
  termMonths: number;
  totalInterest: number;
  totalInsurance: number;
  totalFees: number;
  totalPaid: number;
  cetMonthly: number;
  cetAnnual: number;
  interestSaved: number | null;
  schedule: AmortizationSchedule;
}
