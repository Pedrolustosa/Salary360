import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { InvestmentType } from '../enums/investment-type.enum';

export interface SaveInvestmentRequest {
  name: string;
  type: InvestmentType;
  institution: string | null;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  notes: string | null;
}