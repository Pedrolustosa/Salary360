export interface FinancingCost {
  id: string;
  name: string;
  amount: number;
  financed: boolean;
  countsTowardCet: boolean;
}
