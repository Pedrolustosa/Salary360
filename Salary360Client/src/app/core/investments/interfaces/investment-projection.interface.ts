import { InvestmentProjectionPoint } from './investment-projection-point.interface';
import { InvestmentProjectionScenario } from './investment-projection-scenario.interface';

export interface InvestmentProjection {
  startValue: number;
  monthlyContribution: number;
  horizonMonths: number;
  scenarios: InvestmentProjectionScenario[];
  series: InvestmentProjectionPoint[];
}