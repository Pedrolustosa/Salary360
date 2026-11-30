import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';

export interface DashboardCategorySlice {
  categoryId: string | null;
  name: string | null;
  systemKey: string | null;
  colorKey: CategoryColor | null;
  iconKey: CategoryIcon | null;
  total: number;
  percentOfTotal: number;
  isOther: boolean;
}