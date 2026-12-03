import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, Subscription, catchError, debounceTime, map, merge, of, startWith, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { FieldError } from '../../../shared/field-error/field-error';
import { Icon } from '../../../shared/icon';
import { MoneyInput } from '../../../shared/money-input/money-input';
import { MonthYearPicker } from '../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../shared/month-year-picker/interfaces/month-year-value.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { shiftCompetence } from '../../../shared/utils/shift-competence';
import { GoalListStatus } from '../../goals/enums/goal-list-status.enum';
import { GoalListItem } from '../../goals/interfaces/goal-list-item.interface';
import { GoalService } from '../../goals/services/goal.service';
import { InvestmentListStatus } from '../../../core/investments/enums/investment-list-status.enum';
import { InvestmentListItem } from '../../../core/investments/interfaces/investment-list-item.interface';
import { InvestmentService } from '../../../core/investments/investment.service';
import { AllocationLineType } from '../enums/allocation-line-type.enum';
import { AllocationLine } from '../interfaces/allocation-line.interface';
import { SalaryAllocation } from '../interfaces/salary-allocation.interface';
import { AllocationService } from '../services/allocation.service';
import { FinancialProfileService } from '../../financial-profile/services/financial-profile.service';
import { AllocationLineGroup } from '../types/allocation-line-group.type';
import { applyAllocationLineErrors } from '../utils/allocation-line-errors';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

const MAX_NAME = 100;
const MAX_LINES = 50;
const GOALS_PAGE_SIZE = 50;
const INVESTMENTS_PAGE_SIZE = 50;

@Component({
  selector: 'app-allocations-page',
  imports: [
    FormsModule,
    ReactiveFormsModule,
    TranslatePipe,
    Icon,
    Select,
    MoneyInput,
    MonthYearPicker,
    StatCard,
    Skeleton,
    FieldError,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './allocations-page.html',
  styleUrl: './allocations-page.scss',
})
export class AllocationsPage {
  private readonly fb = inject(FormBuilder);
  private readonly allocations = inject(AllocationService);
  private readonly goals = inject(GoalService);
  private readonly investments = inject(InvestmentService);
  private readonly auth = inject(AuthService);
  protected readonly profiles = inject(FinancialProfileService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private readonly goalsReload$ = new Subject<void>();
  private readonly investmentsReload$ = new Subject<void>();
  private rowSubscriptions = new Subscription();

  protected readonly StatTone = StatTone;
  protected readonly AllocationLineType = AllocationLineType;
  protected readonly MaxName = MAX_NAME;
  protected readonly sectionTypes: readonly AllocationLineType[] = [AllocationLineType.Reserve, AllocationLineType.Investment];

  private readonly now = new Date();
  protected readonly competence = signal<MonthYearValue>({
    year: this.now.getFullYear(),
    month: this.now.getMonth() + 1,
  });
  protected readonly pickerValue = signal<MonthYearValue>(this.competence());
  protected readonly pendingCompetence = signal<MonthYearValue | null>(null);

  protected readonly allocation = signal<SalaryAllocation | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly saving = signal(false);
  protected readonly copying = signal(false);
  protected readonly copyConfirmOpen = signal(false);
  protected readonly activeGoals = signal<GoalListItem[]>([]);
  private readonly linkedGoals = signal<AllocationLine[]>([]);
  protected readonly activeInvestments = signal<InvestmentListItem[]>([]);
  private readonly linkedInvestments = signal<AllocationLine[]>([]);

  protected readonly form = this.fb.group({
    reserve: this.fb.array<AllocationLineGroup>([]),
    investment: this.fb.array<AllocationLineGroup>([]),
  });

  private readonly formValue = toSignal(
    this.form.valueChanges.pipe(
      startWith(null),
      map(() => this.form.getRawValue()),
    ),
    { initialValue: this.form.getRawValue() },
  );

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.AllocationsCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.AllocationsUpdate));

  protected readonly lineCount = computed(() => {
    const value = this.formValue();
    return (value.reserve?.length ?? 0) + (value.investment?.length ?? 0);
  });
  protected readonly canAddLine = computed(() => this.canUpdate() && this.lineCount() < MAX_LINES);

  protected readonly reserveTotal = computed(() => this.sum(this.formValue().reserve));
  protected readonly investmentTotal = computed(() => this.sum(this.formValue().investment));
  protected readonly totalAllocated = computed(() => this.reserveTotal() + this.investmentTotal());

  protected readonly reserveDisplay = computed(() => this.money(this.reserveTotal()));
  protected readonly investmentDisplay = computed(() => this.money(this.investmentTotal()));
  protected readonly totalDisplay = computed(() => this.money(this.totalAllocated()));

  protected readonly goalOptions = computed<SelectOption[]>(() => {
    const active = this.activeGoals();
    const known = new Set(active.map((goal) => goal.id));
    const extras = this.linkedGoals()
      .filter((line) => line.goalId && line.goalName && !known.has(line.goalId))
      .map((line) => ({ value: line.goalId as string, label: line.goalName as string }));
    return [
      { value: '', label: this.translate.instant('allocations.noGoal') },
      ...active.map((goal) => ({ value: goal.id, label: goal.name })),
      ...extras,
    ];
  });

  protected readonly investmentOptions = computed<SelectOption[]>(() => {
    const active = this.activeInvestments();
    const known = new Set(active.map((item) => item.id));
    const extras = this.linkedInvestments()
      .filter((line) => line.investmentId && line.investmentName && !known.has(line.investmentId))
      .map((line) => ({ value: line.investmentId as string, label: line.investmentName as string }));
    return [
      { value: '', label: this.translate.instant('allocations.noInvestment') },
      ...active.map((item) => ({ value: item.id, label: item.name })),
      ...extras,
    ];
  });

  constructor() {
    this.destroyRef.onDestroy(() => this.rowSubscriptions.unsubscribe());

    merge(toObservable(this.competence), this.reload$)
      .pipe(
        debounceTime(150),
        tap(() => {
          this.loading.set(true);
          this.error.set(false);
        }),
        switchMap(() => {
          const { year, month } = this.competence();
          return this.allocations.get(year, month).pipe(
            tap((result) => this.populate(result ?? null)),
            catchError(() => {
              this.loading.set(false);
              this.error.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(of(undefined), this.goalsReload$, this.goals.changed$)
      .pipe(
        switchMap(() =>
          this.goals.list({ status: GoalListStatus.Active, page: 1, pageSize: GOALS_PAGE_SIZE }).pipe(
            tap((result) => this.activeGoals.set(result.items)),
            catchError(() => {
              this.activeGoals.set([]);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(of(undefined), this.investmentsReload$, this.investments.changed$)
      .pipe(
        switchMap(() =>
          this.investments
            .list({ status: InvestmentListStatus.Active, page: 1, pageSize: INVESTMENTS_PAGE_SIZE })
            .pipe(
              tap((result) => this.activeInvestments.set(result.items)),
              catchError(() => {
                this.activeInvestments.set([]);
                return of(null);
              }),
            ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  protected money(value: number): string {
    return this.privacy.mask(value);
  }

  protected rows(type: AllocationLineType): AllocationLineGroup[] {
    return type === AllocationLineType.Reserve ? this.form.controls.reserve.controls : this.form.controls.investment.controls;
  }

  protected hasInvalidGoalLink(row: AllocationLineGroup): boolean {
    return row.controls.goalId.value !== '' && row.controls.goalName.value === null;
  }

  protected hasInvalidInvestmentLink(row: AllocationLineGroup): boolean {
    return row.controls.investmentId.value !== '' && row.controls.investmentName.value === null;
  }

  protected investmentCurrentValue(row: AllocationLineGroup): string | null {
    const id = row.controls.investmentId.value;
    if (!id) return null;
    const item = this.activeInvestments().find((investment) => investment.id === id);
    return item ? this.money(item.currentValue) : null;
  }

  protected addLine(type: AllocationLineType): void {
    if (!this.canAddLine()) return;
    const array = type === AllocationLineType.Reserve ? this.form.controls.reserve : this.form.controls.investment;
    array.push(this.createRow('', null, '', null, '', null));
    this.form.markAsDirty();
  }

  protected removeLine(type: AllocationLineType, index: number): void {
    const array = type === AllocationLineType.Reserve ? this.form.controls.reserve : this.form.controls.investment;
    array.removeAt(index);
    this.form.markAsDirty();
  }

  protected previousMonth(): void {
    this.requestCompetence(shiftCompetence(this.competence(), -1));
  }

  protected nextMonth(): void {
    this.requestCompetence(shiftCompetence(this.competence(), 1));
  }

  protected onCompetenceChange(value: MonthYearValue | null): void {
    if (!value) return;
    this.requestCompetence(value);
  }

  protected discardConfirmed(): void {
    const target = this.pendingCompetence();
    this.pendingCompetence.set(null);
    if (target) this.applyCompetence(target);
  }

  protected discardCancelled(): void {
    this.pendingCompetence.set(null);
    this.pickerValue.set({ ...this.competence() });
  }

  protected askCopyPrevious(): void {
    if (!this.canCreate() || this.copying()) return;
    if (this.lineCount() > 0 || this.allocation()) {
      this.copyConfirmOpen.set(true);
      return;
    }
    this.copyPrevious();
  }

  protected cancelCopy(): void {
    this.copyConfirmOpen.set(false);
  }

  protected copyPrevious(): void {
    this.copyConfirmOpen.set(false);
    if (!this.canCreate() || this.copying()) return;
    const current = this.competence();
    const previous = shiftCompetence(current, -1);
    this.copying.set(true);
    this.allocations
      .copy({ fromYear: previous.year, fromMonth: previous.month, toYear: current.year, toMonth: current.month })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.copying.set(false);
          this.toastr.success(this.translate.instant('toast.allocationCopied', { count: result.copiedLines }));
          if (result.droppedGoalLinks > 0) {
            this.toastr.warning(this.translate.instant('toast.allocationLinksDropped', { count: result.droppedGoalLinks }));
          }
          this.reload$.next();
        },
        error: () => this.copying.set(false),
      });
  }

  protected save(): void {
    if (!this.canUpdate() || this.saving()) return;
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { year, month } = this.competence();
    const reserve = this.form.controls.reserve.controls.map((row) => this.toInput(row, AllocationLineType.Reserve));
    const investment = this.form.controls.investment.controls.map((row) => this.toInput(row, AllocationLineType.Investment));

    this.saving.set(true);
    this.allocations
      .save({ year, month, lines: [...reserve, ...investment] })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.saving.set(false);
          this.toastr.success(this.translate.instant('toast.allocationSaved'));
          this.populate(result);
        },
        error: (failure: unknown) => {
          this.saving.set(false);
          const groups = [...this.form.controls.reserve.controls, ...this.form.controls.investment.controls];
          applyAllocationLineErrors(groups, failure);
          this.goalsReload$.next();
          this.investmentsReload$.next();
        },
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  private requestCompetence(value: MonthYearValue): void {
    const current = this.competence();
    if (value.year === current.year && value.month === current.month) return;
    if (this.form.dirty) {
      this.pendingCompetence.set(value);
      return;
    }
    this.applyCompetence(value);
  }

  private applyCompetence(value: MonthYearValue): void {
    this.form.markAsPristine();
    this.pickerValue.set(value);
    this.competence.set(value);
  }

  private toInput(row: AllocationLineGroup, type: AllocationLineType) {
    const value = row.getRawValue();
    return {
      name: value.name.trim(),
      type,
      amount: value.amount ?? 0,
      goalId: type === AllocationLineType.Reserve && value.goalId ? value.goalId : null,
      investmentId: type === AllocationLineType.Investment && value.investmentId ? value.investmentId : null,
    };
  }

  private populate(allocation: SalaryAllocation | null): void {
    this.allocation.set(allocation);
    this.resetRowSubscriptions();
    this.form.controls.reserve.clear({ emitEvent: false });
    this.form.controls.investment.clear({ emitEvent: false });

    const lines = [...(allocation?.lines ?? [])].sort((a, b) => a.order - b.order);
    this.linkedGoals.set(lines.filter((line) => line.type === AllocationLineType.Reserve));
    this.linkedInvestments.set(lines.filter((line) => line.type === AllocationLineType.Investment));
    for (const line of lines) {
      const row = this.createRow(
        line.name,
        line.amount,
        line.goalId ?? '',
        line.goalName,
        line.investmentId ?? '',
        line.investmentName,
      );
      const array = line.type === AllocationLineType.Reserve ? this.form.controls.reserve : this.form.controls.investment;
      array.push(row, { emitEvent: false });
    }

    if (this.canUpdate()) this.form.enable({ emitEvent: false });
    else this.form.disable({ emitEvent: false });
    this.form.markAsPristine();
    this.form.updateValueAndValidity();
    this.loading.set(false);
    this.error.set(false);
  }

  private resetRowSubscriptions(): void {
    this.rowSubscriptions.unsubscribe();
    this.rowSubscriptions = new Subscription();
  }

  private createRow(
    name: string,
    amount: number | null,
    goalId: string,
    goalName: string | null,
    investmentId: string,
    investmentName: string | null,
  ): AllocationLineGroup {
    const group: AllocationLineGroup = this.fb.group({
      name: this.fb.control(name, { nonNullable: true, validators: [Validators.required, Validators.maxLength(MAX_NAME)] }),
      amount: this.fb.control<number | null>(amount, { validators: [Validators.required, Validators.min(0.01)] }),
      goalId: this.fb.control(goalId, { nonNullable: true }),
      goalName: this.fb.control<string | null>(goalName),
      investmentId: this.fb.control(investmentId, { nonNullable: true }),
      investmentName: this.fb.control<string | null>(investmentName),
    });

    this.rowSubscriptions.add(
      group.controls.goalId.valueChanges.subscribe((id) => {
        if (!id) {
          group.controls.goalName.setValue(null, { emitEvent: false });
          return;
        }
        const goal = this.activeGoals().find((item) => item.id === id);
        const resolvedName = goal?.name ?? this.linkedGoals().find((line) => line.goalId === id)?.goalName ?? null;
        group.controls.goalName.setValue(resolvedName, { emitEvent: false });
        if (resolvedName && !group.controls.name.value.trim()) group.controls.name.setValue(resolvedName);
      }),
    );

    this.rowSubscriptions.add(
      group.controls.investmentId.valueChanges.subscribe((id) => {
        if (!id) {
          group.controls.investmentName.setValue(null, { emitEvent: false });
          return;
        }
        const investment = this.activeInvestments().find((item) => item.id === id);
        const resolvedName =
          investment?.name ?? this.linkedInvestments().find((line) => line.investmentId === id)?.investmentName ?? null;
        group.controls.investmentName.setValue(resolvedName, { emitEvent: false });
        if (resolvedName && !group.controls.name.value.trim()) group.controls.name.setValue(resolvedName);
      }),
    );

    return group;
  }

  private sum(rows: readonly { amount?: number | null }[] | undefined): number {
    return (rows ?? []).reduce((total, row) => total + (row.amount ?? 0), 0);
  }
}