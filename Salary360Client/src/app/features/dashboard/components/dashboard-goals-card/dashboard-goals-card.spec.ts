import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { CategoryColor } from '../../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../../shared/enums/category-icon.enum';
import { DashboardGoals } from '../../interfaces/dashboard-goals.interface';
import { DashboardGoalsCard } from './dashboard-goals-card';

describe('DashboardGoalsCard', () => {
  let fixture: ComponentFixture<DashboardGoalsCard>;

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  const goals: DashboardGoals = {
    items: [
      {
        id: 'g1',
        name: 'Emergency',
        savedAmount: 2000,
        targetAmount: 10000,
        progress: 0.2,
        deadlineYear: 2027,
        deadlineMonth: 12,
        pace: 'OnTrack',
        requiredPerMonth: 500,
        colorKey: CategoryColor.Blue,
        iconKey: CategoryIcon.Sparkles,
        isCompleted: false,
        plannedThisMonth: 300,
        contributedThisMonth: 100,
        pendingThisMonth: 200,
      },
    ],
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardGoalsCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardGoalsCard);
  });

  it('should show loading', () => {
    fixture.componentRef.setInput('loading', true);
    fixture.detectChanges();
    expect(root().querySelector('app-skeleton')).not.toBeNull();
  });

  it('should show error', () => {
    fixture.componentRef.setInput('error', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.states.error');
  });

  it('should show empty', () => {
    fixture.componentRef.setInput('data', { items: [] });
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.goals.empty');
    expect(root().textContent).toContain('dashboard.goals.cta');
  });

  it('should show goal progress', async () => {
    fixture.componentRef.setInput('data', goals);
    fixture.detectChanges();
    await fixture.whenStable();
    const text = root().textContent as string;
    expect(text).toContain('Emergency');
    expect(text).toContain('dashboard.goals.pending');
    expect(text).toContain('dashboard.goals.viewAll');
  });
});