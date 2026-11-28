export interface FinancingOverview {
  totalOutstandingBalance: number;
  nextInstallmentsTotal: number;
  percentOfNetSalary: number | null;
  netSalary: number | null;
  contractedPlansCount: number;
}
