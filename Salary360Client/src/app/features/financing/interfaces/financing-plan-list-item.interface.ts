import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';

export interface FinancingPlanListItem {
  id: string;
  name: string;
  assetType: FinancedAssetType;
  assetValue: number;
  downPayment: number;
  termMonths: number;
  status: FinancingPlanStatus;
  proposalCount: number;
  contractedProposalId: string | null;
  downPaymentGoalId: string | null;
  updatedAtUtc: string;
}
