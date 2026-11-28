import { FinancingComparison } from './financing-comparison.interface';
import { FinancingInsight } from './financing-insight.interface';
import { IncomeCommitment } from './income-commitment.interface';
import { SystemSimulationSummary } from './system-simulation-summary.interface';

export interface SimulationResult {
  assetValue: number;
  downPayment: number;
  financedAmount: number;
  upfrontCosts: number;
  systems: SystemSimulationSummary[];
  comparison: FinancingComparison | null;
  insights: FinancingInsight[];
  incomeCommitment: IncomeCommitment | null;
}
