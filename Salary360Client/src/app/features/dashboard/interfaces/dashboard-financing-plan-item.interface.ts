export interface DashboardFinancingPlanItem {
  planId: string;
  name: string;
  outstandingBalance: number;
  currentMonthInstallment: number | null;
  nextInstallmentYear: number | null;
  nextInstallmentMonth: number | null;
  percentOfNet: number | null;
}