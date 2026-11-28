import { FinancedAssetType } from '../enums/financed-asset-type.enum';

export interface SaveFinancingPlanRequest {
  name: string;
  assetType: FinancedAssetType;
  assetValue: number;
  downPayment: number;
  termMonths: number;
  downPaymentGoalId: string | null;
  notes: string | null;
}
