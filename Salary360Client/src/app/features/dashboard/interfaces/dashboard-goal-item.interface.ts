import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';

export interface DashboardGoalItem {
  id: string;
  name: string;
  savedAmount: number;
  targetAmount: number;
  progress: number;
  deadlineYear: number;
  deadlineMonth: number;
  pace: string;
  requiredPerMonth: number;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  isCompleted: boolean;
  plannedThisMonth: number;
  contributedThisMonth: number;
  pendingThisMonth: number;
}