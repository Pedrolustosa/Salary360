import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { InvestmentClass } from '../enums/investment-class.enum';
import { InvestmentType } from '../enums/investment-type.enum';

export interface PortfolioHoldingShare {
  investmentId: string;
  name: string;
  type: InvestmentType;
  class: InvestmentClass;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  currentValue: number;
  sharePercent: number;
}