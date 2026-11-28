import { DestroyRef, Injectable, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { Observable, Subject, catchError, debounceTime, merge, of, switchMap, tap } from 'rxjs';
import { SalaryService } from '../../../core/salaries/salary.service';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { ExpenseChangeScope } from '../enums/expense-change-scope.enum';
import { ExpenseType } from '../enums/expense-type.enum';
import { CopyExpensesResult } from '../interfaces/copy-expenses-result.interface';
import { Expense } from '../interfaces/expense.interface';
import { ExpenseCategoryListItem } from '../interfaces/expense-category-list-item.interface';
import { ExpenseListItem } from '../interfaces/expense-list-item.interface';
import { ExpenseMonthSummary } from '../interfaces/expense-month-summary.interface';
import { ExpenseSeriesPoint } from '../interfaces/expense-series-point.interface';
import { seriesFromMonths, shiftCompetence } from '../utils/competence';
import { ExpenseCategoryService } from './expense-category.service';
import { ExpenseService } from './expense.service';

@Injectable()
export class ExpensesPageFacade {
  private readonly expenses = inject(ExpenseService);
  private readonly categoriesApi = inject(ExpenseCategoryService);
  private readonly salaries = inject(SalaryService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();

  readonly pageSize = 20;

  readonly competence = signal<MonthYearValue>(this.currentCompetence());
  readonly page = signal(1);
  readonly categoryFilter = signal('');
  readonly typeFilter = signal('');
  readonly paidFilter = signal('');

  readonly categories = signal<ExpenseCategoryListItem[]>([]);
  readonly summary = signal<ExpenseMonthSummary | null>(null);
  readonly summaryLoading = signal(true);
  readonly summaryError = signal(false);
  readonly series = signal<ExpenseSeriesPoint[]>([]);
  readonly seriesLoading = signal(true);
  readonly seriesError = signal(false);
  readonly items = signal<ExpenseListItem[]>([]);
  readonly totalCount = signal(0);
  readonly listLoading = signal(true);
  readonly listError = signal(false);

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  private readonly listQuery = computed(() => ({
    year: this.competence().year,
    month: this.competence().month,
    categoryId: this.categoryFilter() || null,
    type: (this.typeFilter() || null) as ExpenseType | null,
    isPaid: this.paidFilter() === '' ? null : this.paidFilter() === 'true',
    page: this.page(),
    pageSize: this.pageSize,
  }));

  constructor() {
    this.loadCategories();
    this.bindSummary();
    this.bindSeries();
    this.bindList();
    this.categoriesApi.changed$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.loadCategories());
  }

  reload(): void {
    this.reload$.next();
  }

  loadCategories(): void {
    this.categoriesApi
      .list()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => this.categories.set(items),
        error: () => this.categories.set([]),
      });
  }

  setPaid(id: string, isPaid: boolean): Observable<Expense> {
    return this.expenses.setPaid(id, isPaid).pipe(tap(() => this.reload()));
  }

  delete(id: string, scope: ExpenseChangeScope): Observable<void> {
    return this.expenses.delete(id, scope).pipe(tap(() => this.reload()));
  }

  copyPreviousMonth(): Observable<CopyExpensesResult> {
    const current = this.competence();
    const previous = shiftCompetence(current, -1);
    return this.expenses
      .copy({
        fromYear: previous.year,
        fromMonth: previous.month,
        toYear: current.year,
        toMonth: current.month,
        onlyFixed: true,
      })
      .pipe(tap(() => this.reload()));
  }

  private currentCompetence(): MonthYearValue {
    const now = new Date();
    return { year: now.getFullYear(), month: now.getMonth() + 1 };
  }

  private bindSummary(): void {
    this.competenceTrigger()
      .pipe(
        tap(() => {
          this.summaryLoading.set(true);
          this.summaryError.set(false);
        }),
        switchMap(() => {
          const { year, month } = this.competence();
          return this.expenses.summary(year, month).pipe(
            tap((data) => {
              this.summary.set(data);
              this.summaryLoading.set(false);
            }),
            catchError(() => {
              this.summary.set(null);
              this.summaryLoading.set(false);
              this.summaryError.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private bindSeries(): void {
    this.competenceTrigger()
      .pipe(
        tap(() => {
          this.seriesLoading.set(true);
          this.seriesError.set(false);
        }),
        switchMap(() => {
          const range = seriesFromMonths(this.competence(), 12);
          return this.expenses.series(range.from.year, range.from.month, range.to.year, range.to.month).pipe(
            tap((data) => {
              this.series.set(data);
              this.seriesLoading.set(false);
            }),
            catchError(() => {
              this.series.set([]);
              this.seriesLoading.set(false);
              this.seriesError.set(true);
              return of([]);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private bindList(): void {
    merge(toObservable(this.listQuery), this.reload$, this.expenses.changed$, this.salaries.changed$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(() =>
          this.expenses.list(this.listQuery()).pipe(
            tap((result) => {
              this.items.set(result.items);
              this.totalCount.set(result.total);
              this.page.set(result.page);
              this.listLoading.set(false);
            }),
            catchError(() => {
              this.items.set([]);
              this.totalCount.set(0);
              this.listLoading.set(false);
              this.listError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private competenceTrigger(): Observable<unknown> {
    return merge(
      toObservable(this.competence),
      this.reload$,
      this.expenses.changed$,
      this.salaries.changed$,
    ).pipe(debounceTime(200));
  }
}
