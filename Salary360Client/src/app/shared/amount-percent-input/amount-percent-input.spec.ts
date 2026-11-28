import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageCode } from '../../core/i18n/enums/language-code.enum';
import { LanguageService } from '../../core/i18n/language.service';
import { AmountPercentInput } from './amount-percent-input';

describe('AmountPercentInput', () => {
  let fixture: ComponentFixture<AmountPercentInput>;
  let component: AmountPercentInput;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AmountPercentInput],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService],
    }).compileComponents();

    await TestBed.inject(LanguageService).set(LanguageCode.PtBr);
    fixture = TestBed.createComponent(AmountPercentInput);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('baseValue', 200000);
    fixture.detectChanges();
  });

  it('should write and format an absolute amount', () => {
    component.writeValue(10000);
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toMatch(/10\.000,00/);
  });

  it('should emit absolute amount from percent mode', () => {
    let value: number | null = null;
    component.registerOnChange((next) => (value = next));
    component['onModeChange']('percent');
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    input.value = '20';
    input.dispatchEvent(new Event('input'));
    expect(value).toBe(40000);
  });
});
