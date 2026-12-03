import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../core/i18n/language.service';
import { PrivacyModeService } from '../../core/privacy/privacy-mode.service';
import { PrivacyMoneyPipe } from './privacy-money.pipe';

@Component({
  imports: [PrivacyMoneyPipe],
  template: `<span id="amount">{{ 1234.5 | privacyMoney }}</span>`,
})
class Host {}

describe('PrivacyMoneyPipe', () => {
  it('should hide the formatted amount and react to the signal', () => {
    TestBed.configureTestingModule({ providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), LanguageService] });
    const fixture = TestBed.createComponent(Host);
    fixture.detectChanges();
    const node = fixture.nativeElement.querySelector('#amount') as HTMLElement;
    expect(node.textContent).toContain('1.234,50');
    expect(node.textContent).not.toContain('••••');

    TestBed.inject(PrivacyModeService).setEnabled(true);
    fixture.detectChanges();
    expect(node.textContent).toBe('••••');
    expect(node.textContent).not.toContain('1.234');
    expect(node.textContent).not.toContain('1234');
  });
});
