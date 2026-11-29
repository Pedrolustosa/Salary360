import { MovementKind } from '../enums/movement-kind.enum';

export interface ListMovementsQuery {
  kind?: MovementKind | null;
  page?: number;
  pageSize?: number;
}