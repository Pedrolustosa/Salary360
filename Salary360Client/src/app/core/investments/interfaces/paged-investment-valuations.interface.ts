import { InvestmentValuation } from './investment-valuation.interface';

export interface PagedInvestmentValuations {
  items: InvestmentValuation[];
  page: number;
  pageSize: number;
  totalCount: number;
}