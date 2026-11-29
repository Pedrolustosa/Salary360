import { MovementKind } from '../enums/movement-kind.enum';

export interface SaveMovementRequest {
  kind: MovementKind;
  amount: number;
  year: number;
  month: number;
  note: string | null;
}