import { MonthYearValue } from '../month-year-picker/interfaces/month-year-value.interface';

export function shiftCompetence(value: MonthYearValue, delta: number): MonthYearValue {
  const date = new Date(value.year, value.month - 1 + delta, 1);
  return { year: date.getFullYear(), month: date.getMonth() + 1 };
}
