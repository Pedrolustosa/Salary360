import { ExtraAmortizationEffect } from '../enums/extra-amortization-effect.enum';

export interface FinancingExtraPaymentRequest {
  amount: number;
  effect: ExtraAmortizationEffect;
  offsetMonths?: number | null;
  year?: number | null;
  month?: number | null;
}
