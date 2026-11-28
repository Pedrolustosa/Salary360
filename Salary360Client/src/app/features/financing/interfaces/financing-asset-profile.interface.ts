import { FinancedAssetType } from '../enums/financed-asset-type.enum';

export interface FinancingAssetProfile {
  assetType: FinancedAssetType;
  maxTermMonths: number;
  suggestedCostKeys: string[];
}
