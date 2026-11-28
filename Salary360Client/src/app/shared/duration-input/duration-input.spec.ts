import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { DurationInput } from './duration-input';

describe('DurationInput', () => {
  let fixture: ComponentFixture<DurationInput>;
  let component: DurationInput;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DurationInput],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' })],
    }).compileComponents();

    fixture = TestBed.createComponent(DurationInput);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should write months and keep months as the CVA value', () => {
    component.writeValue(360);
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toBe('360');
  });

  it('should convert years mode input into months', () => {
    let value: number | null = null;
    component.registerOnChange((next) => (value = next));
    component['onModeChange']('years');
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    input.value = '30';
    input.dispatchEvent(new Event('input'));
    expect(value).toBe(360);
  });
});
