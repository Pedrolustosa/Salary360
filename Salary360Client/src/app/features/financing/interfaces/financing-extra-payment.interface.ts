import { ExtraAmortizationEffect } from '../enums/extra-amortization-effect.enum';

export interface FinancingExtraPayment {
  id: string;
  year: number;
  month: number;
  amount: number;
  effect: ExtraAmortizationEffect;
  createdAtUtc: string;
}
