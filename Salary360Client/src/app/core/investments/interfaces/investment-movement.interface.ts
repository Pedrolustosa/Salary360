import { MovementKind } from '../enums/movement-kind.enum';

export interface InvestmentMovement {
  id: string;
  kind: MovementKind;
  amount: number;
  year: number;
  month: number;
  note: string | null;
  createdAtUtc: string;
}