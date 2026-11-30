import { DashboardInvestmentSlice } from './dashboard-investment-slice.interface';

export interface DashboardInvestments {
  totalCurrentValue: number;
  totalNetInvested: number;
  totalResult: number;
  returnPercent: number | null;
  isEstimatedFromCost: boolean;
  byClass: DashboardInvestmentSlice[];
}