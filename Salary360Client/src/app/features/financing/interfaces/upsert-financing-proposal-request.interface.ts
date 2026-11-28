import { AmortizationSystem } from '../enums/amortization-system.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingCostRequest } from './financing-cost-request.interface';

export interface UpsertFinancingProposalRequest {
  institution: string;
  amortizationSystem: AmortizationSystem;
  rateKind: RateKind;
  ratePercent: number;
  insurancePercentPerMonth: number;
  monthlyFee: number;
  notes: string | null;
  costs: FinancingCostRequest[] | null;
}
