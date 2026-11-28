import { CategoryColor } from '../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../shared/enums/category-icon.enum';
import { GoalPace } from '../enums/goal-pace.enum';
import { GoalType } from '../enums/goal-type.enum';
import { GoalProjection } from './goal-projection.interface';
import { GoalSeriesPoint } from './goal-series-point.interface';

export interface GoalDetail {
  id: string;
  name: string;
  type: GoalType;
  targetAmount: number;
  initialAmount: number;
  savedAmount: number;
  progress: number;
  remainingAmount: number;
  startYear: number;
  startMonth: number;
  deadlineYear: number;
  deadlineMonth: number;
  monthsRemaining: number;
  requiredPerMonth: number;
  pace: GoalPace;
  colorKey: CategoryColor;
  iconKey: CategoryIcon;
  notes: string | null;
  isArchived: boolean;
  isCompleted: boolean;
  plannedThisMonth: number;
  contributedThisMonth: number;
  pendingThisMonth: number;
  projection: GoalProjection;
  series: GoalSeriesPoint[];
  createdAtUtc: string;
  updatedAtUtc: string;
}