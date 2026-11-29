import { InvestmentMovement } from './investment-movement.interface';

export interface PagedInvestmentMovements {
  items: InvestmentMovement[];
  page: number;
  pageSize: number;
  totalCount: number;
}