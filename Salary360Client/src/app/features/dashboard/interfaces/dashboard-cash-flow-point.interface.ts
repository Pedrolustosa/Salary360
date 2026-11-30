export interface DashboardCashFlowPoint {
  year: number;
  month: number;
  netAmount: number | null;
  expensesTotal: number | null;
  plannedSavings: number | null;
  freeAmount: number | null;
}