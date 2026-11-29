export interface ProjectionQuery {
  investmentId?: string | null;
  monthlyContribution?: number | null;
  annualRatePercent: number;
  horizonMonths: number;
}