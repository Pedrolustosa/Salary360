import { PortfolioSeriesQuery } from '../../../core/investments/interfaces/portfolio-series-query.interface';

export function trailingSeriesRange(months: number, now: Date = new Date()): PortfolioSeriesQuery {
  const to = new Date(now.getFullYear(), now.getMonth(), 1);
  const from = new Date(to.getFullYear(), to.getMonth() - (months - 1), 1);
  return {
    fromYear: from.getFullYear(),
    fromMonth: from.getMonth() + 1,
    toYear: to.getFullYear(),
    toMonth: to.getMonth() + 1,
  };
}