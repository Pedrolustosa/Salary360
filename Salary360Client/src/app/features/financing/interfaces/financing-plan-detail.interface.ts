import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { FinancingExtraPayment } from './financing-extra-payment.interface';
import { FinancingProposalSummary } from './financing-proposal-summary.interface';

export interface FinancingPlanDetail {
  id: string;
  name: string;
  assetType: FinancedAssetType;
  assetValue: number;
  downPayment: number;
  termMonths: number;
  downPaymentGoalId: string | null;
  notes: string | null;
  status: FinancingPlanStatus;
  contractedProposalId: string | null;
  firstInstallmentYear: number | null;
  firstInstallmentMonth: number | null;
  proposals: FinancingProposalSummary[];
  extraPayments: FinancingExtraPayment[];
  createdAtUtc: string;
  updatedAtUtc: string;
}
