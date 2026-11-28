import { AmortizationSystem } from '../enums/amortization-system.enum';

export interface FinancingProposalRanking {
  proposalId: string;
  institution: string;
  amortizationSystem: AmortizationSystem;
  firstInstallment: number;
  cetAnnual: number;
  totalCost: number;
  rankByCet: number;
  rankByTotalCost: number;
}
