import { ConfettiPiece } from '../../../layout/interfaces/confetti-piece.interface';

const CONFETTI_COUNT = 50;
const CONFETTI_COLORS = ['#10b981', '#0ea5e9', '#8b5cf6', '#f59e0b', '#ec4899', '#ef4444'];

export function createGoalConfetti(): ConfettiPiece[] {
  return Array.from({ length: CONFETTI_COUNT }, (_, index) => ({
    left: Math.random() * 100,
    size: 6 + Math.random() * 8,
    delay: Math.random() * 1.5,
    duration: 2.5 + Math.random() * 2.5,
    color: CONFETTI_COLORS[index % CONFETTI_COLORS.length],
    round: index % 3 === 0,
  }));
}