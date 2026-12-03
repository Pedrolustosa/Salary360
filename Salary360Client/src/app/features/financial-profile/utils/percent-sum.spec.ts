import { percentsSumTo100, roundPercent } from './percent-sum';

describe('percent sum', () => {
  it('should accept cents that round to 100', () => {
    expect(percentsSumTo100(33.33, 33.33, 33.34)).toBe(true);
    expect(roundPercent(33.335)).toBe(33.34);
  });

  it('should reject a sum that is one cent short', () => {
    expect(percentsSumTo100(33.33, 33.33, 33.33)).toBe(false);
  });
});
