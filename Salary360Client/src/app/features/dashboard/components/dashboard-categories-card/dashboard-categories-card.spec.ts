import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService, TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../../../core/i18n/language.service';
import { CategoryColor } from '../../../../shared/enums/category-color.enum';
import { CategoryIcon } from '../../../../shared/enums/category-icon.enum';
import { DashboardExpensesByCategory } from '../../interfaces/dashboard-expenses-by-category.interface';
import { DashboardCategoriesCard } from './dashboard-categories-card';

describe('DashboardCategoriesCard', () => {
  let fixture: ComponentFixture<DashboardCategoriesCard>;

  interface Internals {
    labels(): string[];
    values(): number[];
    empty(): boolean;
  }

  function internals(): Internals {
    return fixture.componentInstance as unknown as Internals;
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardCategoriesCard],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' }), provideRouter([]), LanguageService],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardCategoriesCard);
    TestBed.inject(TranslateService).use('pt-BR');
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

  it('should show empty and cta', () => {
    fixture.componentRef.setInput('data', { slices: [] });
    fixture.componentRef.setInput('canCreate', true);
    fixture.detectChanges();
    expect(root().textContent).toContain('dashboard.categories.empty');
    expect(root().textContent).toContain('dashboard.categories.cta');
  });

  it('should label Other slices and build doughnut values', () => {
    const data: DashboardExpensesByCategory = {
      slices: [
        {
          categoryId: 'c1',
          name: 'Food',
          systemKey: null,
          colorKey: CategoryColor.Orange,
          iconKey: CategoryIcon.ShoppingBag,
          total: 500,
          percentOfTotal: 50,
          isOther: false,
        },
        {
          categoryId: null,
          name: null,
          systemKey: null,
          colorKey: null,
          iconKey: null,
          total: 150,
          percentOfTotal: 15,
          isOther: true,
        },
      ],
    };
    fixture.componentRef.setInput('data', data);
    fixture.detectChanges();
    expect(internals().empty()).toBe(false);
    expect(internals().labels()).toEqual(['Food', 'dashboard.categories.other']);
    expect(internals().values()).toEqual([500, 150]);
    expect(root().textContent).toContain('dashboard.categories.other');
  });
});