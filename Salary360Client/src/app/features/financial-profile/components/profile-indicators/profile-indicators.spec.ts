import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ProfileIndicatorsCard } from './profile-indicators';

describe('ProfileIndicatorsCard', () => {
  let fixture: ComponentFixture<ProfileIndicatorsCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileIndicatorsCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' })],
    }).compileComponents();
    fixture = TestBed.createComponent(ProfileIndicatorsCard);
  });

  it('should show status text and an icon', () => {
    fixture.componentRef.setInput('indicators', {
      year: 2026,
      month: 12,
      isDefault: false,
      emergencyReserve: { state: 'Ready', actual: 6, target: 6, status: 'OnTarget' },
      savingsRate: { state: 'InsufficientData', actual: null, target: 20, status: null },
      budgetAdherence: null,
      omittedIndicators: [],
    });
    fixture.detectChanges();
    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('financialProfile.status.OnTarget');
    expect(text).toContain('financialProfile.states.insufficientData');
    expect(fixture.nativeElement.querySelector('app-icon')).not.toBeNull();
  });
});
