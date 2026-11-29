import { InvestmentListItem } from './investment-list-item.interface';
import { InvestmentSeriesPoint } from './investment-series-point.interface';
import { MonthlyReturnPoint } from './monthly-return-point.interface';

export interface InvestmentDetail extends InvestmentListItem {
  series: InvestmentSeriesPoint[];
  monthlyReturns: MonthlyReturnPoint[];
}