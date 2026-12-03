import { roundToEven } from '../../../core/format/money';

export function roundPercent(value: number): number {
  return roundToEven(value, 2);
}

export function percentsSumTo100(needs: number, wants: number, future: number): boolean {
  return roundPercent(needs) + roundPercent(wants) + roundPercent(future) === 100;
}
