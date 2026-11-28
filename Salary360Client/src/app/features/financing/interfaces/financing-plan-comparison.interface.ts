import { DownPaymentScenarioPoint } from './down-payment-scenario-point.interface';
import { FinancingInsight } from './financing-insight.interface';
import { FinancingProposalRanking } from './financing-proposal-ranking.interface';

export interface FinancingPlanComparison {
  rankings: FinancingProposalRanking[];
  cetDifferenceBestVsWorst: number | null;
  totalCostDifferenceBestVsWorst: number | null;
  insights: FinancingInsight[];
  downPaymentScenarios: DownPaymentScenarioPoint[];
}
