import { ExtraAmortizationEffect } from '../enums/extra-amortization-effect.enum';

export interface AddFinancingExtraPaymentRequest {
  year: number;
  month: number;
  amount: number;
  effect: ExtraAmortizationEffect;
}
