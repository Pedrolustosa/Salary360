import { InvestmentListItem } from './investment-list-item.interface';

export interface PagedInvestments {
  items: InvestmentListItem[];
  page: number;
  pageSize: number;
  totalCount: number;
}