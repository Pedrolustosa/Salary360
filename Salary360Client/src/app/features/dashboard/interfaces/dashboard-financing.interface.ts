import { DashboardFinancingPlanItem } from './dashboard-financing-plan-item.interface';

export interface DashboardFinancing {
  totalOutstandingBalance: number;
  monthInstallmentsTotal: number;
  percentOfNetSalary: number | null;
  plans: DashboardFinancingPlanItem[];
}