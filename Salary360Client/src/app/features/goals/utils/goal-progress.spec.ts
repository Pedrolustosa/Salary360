import { progressPercent } from './goal-progress';

describe('progressPercent', () => {
  it('should convert a ratio to a capped percent', () => {
    expect(progressPercent(0.256)).toBeCloseTo(25.6);
    expect(progressPercent(1.8)).toBe(100);
    expect(progressPercent(-1)).toBe(0);
    expect(progressPercent(null)).toBe(0);
  });
});