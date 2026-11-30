import { UpcomingItemKind } from '../enums/upcoming-item-kind.enum';

export interface DashboardUpcomingItem {
  kind: UpcomingItemKind;
  name: string;
  categoryName: string | null;
  dueYear: number | null;
  dueMonth: number | null;
  dueDay: number | null;
  amount: number;
  isOverdue: boolean;
  expenseId: string | null;
  financingPlanId: string | null;
}