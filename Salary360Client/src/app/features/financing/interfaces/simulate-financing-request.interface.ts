import { AmortizationSystem } from '../enums/amortization-system.enum';
import { FinancedAssetType } from '../enums/financed-asset-type.enum';
import { RateKind } from '../enums/rate-kind.enum';
import { FinancingCostRequest } from './financing-cost-request.interface';
import { FinancingExtraPaymentRequest } from './financing-extra-payment-request.interface';

export interface SimulateFinancingRequest {
  assetType: FinancedAssetType;
  assetValue: number;
  downPayment: number;
  termMonths: number;
  systems: AmortizationSystem[];
  rateKind: RateKind;
  ratePercent: number;
  insurancePercentPerMonth?: number;
  monthlyFee?: number;
  costs?: FinancingCostRequest[];
  extras?: FinancingExtraPaymentRequest[];
  firstInstallmentYear?: number | null;
  firstInstallmentMonth?: number | null;
  includeIncomeCommitment?: boolean;
}
