import { AlertCategoriesFlag } from '../enums/alert-categories-flag.enum';
import { AlertCategory } from '../enums/alert-category.enum';

const CATEGORY_BITS: Record<AlertCategory, number> = {
  [AlertCategory.Salary]: AlertCategoriesFlag.Salary,
  [AlertCategory.Allocation]: AlertCategoriesFlag.Allocation,
  [AlertCategory.Expenses]: AlertCategoriesFlag.Expenses,
  [AlertCategory.Goals]: AlertCategoriesFlag.Goals,
  [AlertCategory.Financing]: AlertCategoriesFlag.Financing,
  [AlertCategory.Investments]: AlertCategoriesFlag.Investments,
};

export const ALERT_CATEGORY_ORDER: readonly AlertCategory[] = [
  AlertCategory.Salary,
  AlertCategory.Allocation,
  AlertCategory.Expenses,
  AlertCategory.Goals,
  AlertCategory.Financing,
  AlertCategory.Investments,
];

export function isAlertCategoryEnabled(flags: number, category: AlertCategory): boolean {
  return (flags & CATEGORY_BITS[category]) !== 0;
}

export function setAlertCategoryEnabled(flags: number, category: AlertCategory, enabled: boolean): number {
  const bit = CATEGORY_BITS[category];
  return enabled ? flags | bit : flags & ~bit;
}