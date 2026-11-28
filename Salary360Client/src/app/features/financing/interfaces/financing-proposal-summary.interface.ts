import { AmortizationSystem } from '../enums/amortization-system.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingCost } from './financing-cost.interface';

export interface FinancingProposalSummary {
  id: string;
  institution: string;
  amortizationSystem: AmortizationSystem;
  rateKind: RateKind;
  ratePercent: number;
  insurancePercentPerMonth: number;
  monthlyFee: number;
  notes: string | null;
  costs: FinancingCost[];
  firstInstallment: number;
  cetAnnual: number;
  totalCost: number;
}
