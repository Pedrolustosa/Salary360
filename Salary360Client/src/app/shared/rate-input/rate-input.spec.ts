import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { RateInputValue } from './interfaces/rate-input-value.interface';
import { RateInput } from './rate-input';

describe('RateInput', () => {
  let fixture: ComponentFixture<RateInput>;
  let component: RateInput;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RateInput],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' })],
    }).compileComponents();

    fixture = TestBed.createComponent(RateInput);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should write a composite rate value', () => {
    component.writeValue({ percent: 9.5, kind: 'Annual' });
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toBe('9.5');
  });

  it('should emit percent and kind together', () => {
    let value: RateInputValue | null = null;
    component.registerOnChange((next) => (value = next));
    component['onKindChange']('Monthly');
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    input.value = '0.75';
    input.dispatchEvent(new Event('input'));
    expect(value).toEqual({ percent: 0.75, kind: 'Monthly' });
  });
});
