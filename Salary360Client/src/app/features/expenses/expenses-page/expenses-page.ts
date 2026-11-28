import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { formatMoney } from '../../../core/format/money';
import { LanguageService } from '../../../core/i18n/language.service';
import { BarChart } from '../../../shared/bar-chart/bar-chart';
import { BarChartDataset } from '../../../shared/bar-chart/interfaces/bar-chart-dataset.interface';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { DoughnutChart } from '../../../shared/doughnut-chart';
import { Icon } from '../../../shared/icon';
import { Modal } from '../../../shared/modal/modal';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { ExpenseFormDialog } from '../expense-form-dialog/expense-form-dialog';
import { ExpenseChangeScope } from '../enums/expense-change-scope.enum';
import { ExpenseType } from '../enums/expense-type.enum';
import { ExpenseListItem } from '../interfaces/expense-list-item.interface';
import { ExpensesPageFacade } from '../services/expenses-page-facade';
import { categoryColorClasses } from '../../../shared/utils/category-color-classes';
import { categoryDisplayName } from '../utils/category-display';
import { categoryIconName } from '../utils/category-icon-name';
import { shiftCompetence } from '../utils/competence';
import { isExpenseOverdue } from '../utils/expense-overdue';

@Component({
  selector: 'app-expenses-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    MonthYearPicker,
    StatCard,
    DoughnutChart,
    BarChart,
    Skeleton,
    ConfirmDialog,
    Modal,
    SegmentedControl,
    ExpenseFormDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './expenses-page.html',
  styleUrl: './expenses-page.scss',
  providers: [ExpensesPageFacade],
})
export class ExpensesPage {
  private readonly facade = inject(ExpensesPageFacade);
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly StatTone = StatTone;
  protected readonly ExpenseType = ExpenseType;
  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;
  protected readonly isOverdue = isExpenseOverdue;

  private readonly now = new Date();
  protected readonly competence = this.facade.competence;
  protected readonly page = this.facade.page;
  protected readonly pageSize = this.facade.pageSize;
  protected readonly categoryFilter = this.facade.categoryFilter;
  protected readonly typeFilter = this.facade.typeFilter;
  protected readonly paidFilter = this.facade.paidFilter;

  protected readonly categories = this.facade.categories;
  protected readonly summary = this.facade.summary;
  protected readonly summaryLoading = this.facade.summaryLoading;
  protected readonly summaryError = this.facade.summaryError;
  protected readonly series = this.facade.series;
  protected readonly seriesLoading = this.facade.seriesLoading;
  protected readonly seriesError = this.facade.seriesError;
  protected readonly items = this.facade.items;
  protected readonly totalCount = this.facade.totalCount;
  protected readonly listLoading = this.facade.listLoading;
  protected readonly listError = this.facade.listError;

  protected readonly formOpen = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly confirmOpen = signal(false);
  protected readonly deleting = signal<ExpenseListItem | null>(null);
  protected readonly deleteScope = signal(ExpenseChangeScope.This);
  protected readonly scopeModalOpen = signal(false);
  protected readonly copying = signal(false);

  protected readonly scopeOptions: SegmentedOption[] = [
    { value: ExpenseChangeScope.This, labelKey: 'expenses.scope.This' },
    { value: ExpenseChangeScope.ThisAndFollowing, labelKey: 'expenses.scope.ThisAndFollowing' },
    { value: ExpenseChangeScope.All, labelKey: 'expenses.scope.All' },
  ];

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.ExpensesCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.ExpensesUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.ExpensesDelete));
  protected readonly totalPages = this.facade.totalPages;

  protected readonly categoryFilterOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('expenses.allCategories') },
    ...this.categories().map((category) => ({
      value: category.id,
      label: categoryDisplayName(category.name, category.systemKey, (key) => this.translate.instant(key)),
      dotClass: categoryColorClasses(category.colorKey).bg,
    })),
  ]);

  protected readonly typeFilterOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('expenses.allTypes') },
    { value: ExpenseType.Fixed, label: this.translate.instant('expenses.type.Fixed') },
    { value: ExpenseType.Variable, label: this.translate.instant('expenses.type.Variable') },
  ]);

  protected readonly paidFilterOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('expenses.allPaidStatus') },
    { value: 'true', label: this.translate.instant('expenses.paidOnly') },
    { value: 'false', label: this.translate.instant('expenses.unpaidOnly') },
  ]);

  protected readonly netDisplay = computed(() => {
    const summary = this.summary();
    if (!summary || !summary.hasSalary || summary.netAmount == null) return '—';
    return formatMoney(summary.netAmount, this.language.current());
  });

  protected readonly totalDisplay = computed(() => {
    const summary = this.summary();
    if (!summary) return '—';
    return formatMoney(summary.total, this.language.current());
  });

  protected readonly committedDisplay = computed(() => {
    const summary = this.summary();
    if (!summary || summary.committedPercent == null) return '—';
    return `${new Intl.NumberFormat(this.language.current(), { maximumFractionDigits: 1 }).format(summary.committedPercent)}%`;
  });

  protected readonly availableDisplay = computed(() => {
    const summary = this.summary();
    if (!summary || !summary.hasSalary || summary.available == null) return '—';
    return formatMoney(summary.available, this.language.current());
  });

  protected readonly availableTone = computed(() => {
    const available = this.summary()?.available;
    return available != null && available < 0 ? StatTone.Rose : StatTone.Emerald;
  });

  protected readonly doughnutLabels = computed(() =>
    (this.summary()?.byCategory ?? []).map((item) =>
      categoryDisplayName(item.name, item.systemKey, (key) => this.translate.instant(key)),
    ),
  );

  protected readonly doughnutValues = computed(() => (this.summary()?.byCategory ?? []).map((item) => item.total));

  protected readonly doughnutColors = computed(() =>
    (this.summary()?.byCategory ?? []).map((item) => categoryColorClasses(item.colorKey).chart),
  );

  protected readonly barLabels = computed(() => {
    const formatter = new Intl.DateTimeFormat(this.language.current(), { month: 'short', year: '2-digit' });
    return this.series().map((point) => {
      const label = formatter.format(new Date(point.year, point.month - 1, 1));
      return label.charAt(0).toUpperCase() + label.slice(1);
    });
  });

  protected readonly barDatasets = computed<BarChartDataset[]>(() => [
    {
      label: this.translate.instant('expenses.type.Fixed'),
      data: this.series().map((point) => point.totalFixed),
      color: '#0ea5e9',
    },
    {
      label: this.translate.instant('expenses.type.Variable'),
      data: this.series().map((point) => point.totalVariable),
      color: '#f59e0b',
    },
  ]);

  protected readonly yFormatter = (value: number): string => formatMoney(value, this.language.current());

  protected money(value: number): string {
    return formatMoney(value, this.language.current());
  }

  protected categoryLabel(item: ExpenseListItem): string {
    return categoryDisplayName(item.categoryName, item.categorySystemKey, (key) => this.translate.instant(key));
  }

  protected previousMonth(): void {
    this.competence.set(shiftCompetence(this.competence(), -1));
    this.page.set(1);
  }

  protected nextMonth(): void {
    const next = shiftCompetence(this.competence(), 1);
    const max = { year: this.now.getFullYear(), month: this.now.getMonth() + 1 };
    if (next.year > max.year || (next.year === max.year && next.month > max.month)) return;
    this.competence.set(next);
    this.page.set(1);
  }

  protected onCompetenceChange(value: MonthYearValue | null): void {
    if (!value) return;
    this.competence.set(value);
    this.page.set(1);
  }

  protected onCategoryFilter(value: string): void {
    this.categoryFilter.set(value);
    this.page.set(1);
  }

  protected onTypeFilter(value: string): void {
    this.typeFilter.set(value);
    this.page.set(1);
  }

  protected onPaidFilter(value: string): void {
    this.paidFilter.set(value);
    this.page.set(1);
  }

  protected previousPage(): void {
    if (this.page() <= 1) return;
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    if (this.page() >= this.totalPages()) return;
    this.page.update((page) => page + 1);
  }

  protected openCreate(): void {
    this.editingId.set(null);
    this.formOpen.set(true);
  }

  protected openEdit(id: string): void {
    this.editingId.set(id);
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingId.set(null);
  }

  protected onFormSaved(): void {
    this.facade.reload();
  }

  protected onCategoriesChanged(): void {
    this.facade.loadCategories();
  }

  protected togglePaid(item: ExpenseListItem): void {
    if (!this.canUpdate()) return;
    this.facade.setPaid(item.id, !item.isPaid).pipe(takeUntilDestroyed(this.destroyRef)).subscribe();
  }

  protected askDelete(item: ExpenseListItem): void {
    this.deleting.set(item);
    this.deleteScope.set(ExpenseChangeScope.This);
    if (item.seriesId) {
      this.scopeModalOpen.set(true);
    } else {
      this.confirmOpen.set(true);
    }
  }

  protected cancelDelete(): void {
    this.confirmOpen.set(false);
    this.scopeModalOpen.set(false);
    this.deleting.set(null);
  }

  protected onDeleteScopeChange(value: string): void {
    this.deleteScope.set(value as ExpenseChangeScope);
  }

  protected confirmDelete(): void {
    const item = this.deleting();
    if (!item) return;
    this.facade
      .delete(item.id, this.deleteScope())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDelete();
          this.toastr.success(this.translate.instant('toast.expenseDeleted'));
        },
        error: () => this.cancelDelete(),
      });
  }

  protected copyPreviousMonth(): void {
    if (!this.canCreate() || this.copying()) return;
    this.copying.set(true);
    this.facade
      .copyPreviousMonth()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.copying.set(false);
          this.toastr.success(
            this.translate.instant('toast.expensesCopied', { created: result.created, skipped: result.skipped }),
          );
        },
        error: () => this.copying.set(false),
      });
  }

  protected retrySummary(): void {
    this.facade.reload();
  }

  protected retrySeries(): void {
    this.facade.reload();
  }

  protected retryList(): void {
    this.facade.reload();
  }
}
