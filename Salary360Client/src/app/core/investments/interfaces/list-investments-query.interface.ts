import { InvestmentClass } from '../enums/investment-class.enum';
import { InvestmentListStatus } from '../enums/investment-list-status.enum';
import { InvestmentType } from '../enums/investment-type.enum';

export interface ListInvestmentsQuery {
  status: InvestmentListStatus;
  type?: InvestmentType | null;
  class?: InvestmentClass | null;
  page?: number;
  pageSize?: number;
}