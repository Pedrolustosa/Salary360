import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { InvestmentClass } from '../enums/investment-class.enum';
import { InvestmentType } from '../enums/investment-type.enum';

export interface InvestmentListItem {
  id: string;
  name: string;
  type: InvestmentType;
  class: InvestmentClass;
  institution: string | null;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  isArchived: boolean;
  netInvested: number;
  currentValue: number;
  valueAsOfYear: number | null;
  valueAsOfMonth: number | null;
  isEstimatedFromCost: boolean;
  result: number;
  returnPercent: number | null;
  shareOfPortfolioPercent: number | null;
  plannedThisMonth: number;
  contributedThisMonth: number;
  pendingThisMonth: number;
  notes: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}