import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { GoalType } from '../enums/goal-type.enum';

export interface SaveGoalRequest {
  name: string;
  type: GoalType;
  targetAmount: number;
  initialAmount: number;
  deadlineYear: number;
  deadlineMonth: number;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  notes: string | null;
}