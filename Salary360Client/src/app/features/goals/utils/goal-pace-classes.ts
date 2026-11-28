import { GoalPace } from '../enums/goal-pace.enum';
import { GoalPaceClasses } from '../interfaces/goal-pace-classes.interface';

const GOAL_PACE_CLASSES: Record<GoalPace, GoalPaceClasses> = {
  [GoalPace.Completed]: {
    badge: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-950 dark:text-emerald-300',
    bar: 'bg-emerald-500',
  },
  [GoalPace.Ahead]: {
    badge: 'bg-sky-100 text-sky-700 dark:bg-sky-950 dark:text-sky-300',
    bar: 'bg-sky-500',
  },
  [GoalPace.OnTrack]: {
    badge: 'bg-brand-100 text-brand-700 dark:bg-brand-900/50 dark:text-brand-100',
    bar: 'bg-brand-600',
  },
  [GoalPace.Behind]: {
    badge: 'bg-amber-100 text-amber-700 dark:bg-amber-950 dark:text-amber-300',
    bar: 'bg-amber-500',
  },
  [GoalPace.Overdue]: {
    badge: 'bg-rose-100 text-rose-700 dark:bg-rose-950 dark:text-rose-300',
    bar: 'bg-rose-500',
  },
};

export function goalPaceClasses(pace: GoalPace): GoalPaceClasses {
  return GOAL_PACE_CLASSES[pace] ?? GOAL_PACE_CLASSES[GoalPace.OnTrack];
}