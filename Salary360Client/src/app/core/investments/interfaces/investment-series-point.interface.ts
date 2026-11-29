export interface InvestmentSeriesPoint {
  year: number;
  month: number;
  currentValue: number;
  netInvested: number;
  isEstimatedFromCost: boolean;
}