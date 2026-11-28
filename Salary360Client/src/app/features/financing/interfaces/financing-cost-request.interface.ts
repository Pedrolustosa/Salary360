export interface FinancingCostRequest {
  name: string;
  amount: number;
  financed: boolean;
  countsTowardCet: boolean;
}
