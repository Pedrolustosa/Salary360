import { AmortizationSystem } from '../enums/amortization-system.enum';

export interface FinancingComparison {
  cheaperTotalCost: AmortizationSystem | null;
  lowerFirstInstallment: AmortizationSystem | null;
  sacCrossoverMonth: number | null;
  totalCostDifference: number | null;
  firstInstallmentDifference: number | null;
}
