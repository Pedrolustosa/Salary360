import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { startWith, map, merge } from 'rxjs';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';
import { Modal } from '../../../shared/modal/modal';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { Tabs } from '../../../shared/tabs/tabs';
import { TabItem } from '../../../shared/tabs/interfaces/tab-item.interface';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { ExpenseCategoryService } from '../../expenses/services/expense-category.service';
import { ExpenseCategoryListItem } from '../../expenses/interfaces/expense-category-list-item.interface';
import { GoalListStatus } from '../../goals/enums/goal-list-status.enum';
import { GoalService } from '../../goals/services/goal.service';
import { BudgetGroup } from '../enums/budget-group';
import { ProfileIndicators } from '../interfaces/profile-indicators.interface';
import { FinancialProfileService } from '../services/financial-profile.service';
import { percentsSumTo100, roundPercent } from '../utils/percent-sum';
import { ProfileCategoryGroups } from '../components/profile-category-groups/profile-category-groups';
import { ProfileFooterBar } from '../components/profile-footer-bar/profile-footer-bar';
import { ProfileGoalsForm } from '../components/profile-goals-form/profile-goals-form';
import { ProfileIndicatorsCard } from '../components/profile-indicators/profile-indicators';
import { ProfileModelEditor } from '../components/profile-model-editor/profile-model-editor';
import { ProfilePreferencesForm } from '../components/profile-preferences-form/profile-preferences-form';

@Component({
  selector: 'app-financial-profile-page',
  imports: [
    ReactiveFormsModule,
    TranslatePipe,
    Tabs,
    Skeleton,
    Modal,
    ProfileGoalsForm,
    ProfileModelEditor,
    ProfileCategoryGroups,
    ProfilePreferencesForm,
    ProfileIndicatorsCard,
    ProfileFooterBar,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financial-profile-page.html',
  styleUrl: './financial-profile-page.scss',
})
export class FinancialProfilePage implements OnInit {
  private readonly api = inject(FinancialProfileService);
  private readonly categoriesApi = inject(ExpenseCategoryService);
  private readonly goalsApi = inject(GoalService);
  private readonly auth = inject(AuthService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);

  protected readonly canUpdate = this.auth.hasPermission(Permission.FinancialProfileUpdate);
  protected readonly tab = signal('goals');
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly saving = signal(false);
  protected readonly isDefault = signal(true);
  protected readonly categories = signal<ExpenseCategoryListItem[]>([]);
  protected readonly goalOptions = signal<SelectOption[]>([]);
  protected readonly groups = signal<Record<string, BudgetGroup | ''>>({});
  protected readonly indicators = signal<ProfileIndicators | null>(null);
  protected readonly indicatorsLoading = signal(false);
  protected readonly indicatorsError = signal(false);
  protected readonly restoreOpen = signal(false);
  protected readonly discardOpen = signal(false);
  protected readonly groupsDirty = signal(false);
  protected readonly formDirty = signal(false);

  protected readonly tabs: TabItem[] = [
    { id: 'goals', labelKey: 'financialProfile.tabs.goals' },
    { id: 'categories', labelKey: 'financialProfile.tabs.categories' },
    { id: 'preferences', labelKey: 'financialProfile.tabs.preferences' },
    { id: 'indicators', labelKey: 'financialProfile.tabs.indicators' },
  ];

  protected readonly paydayOptions: SelectOption[] = Array.from({ length: 31 }, (_, index) => {
    const day = String(index + 1);
    return { value: day, label: day };
  });

  protected readonly form = this.formBuilder.nonNullable.group({
    emergencyReserveMonths: 6,
    emergencyGoalId: '',
    targetSavingsRatePercent: '20',
    allocationModel: 'FiftyThirtyTwenty',
    needsPercent: '50',
    wantsPercent: '30',
    futurePercent: '20',
    salaryPayday: '5',
    defaultSimulatorHorizonMonths: '12',
    defaultInvestmentAnnualRatePercent: '',
    privacyMode: false,
    defaultDashboardMonths: '6',
    notes: '',
  });

  private readonly formValue = toSignal(
    merge(this.form.valueChanges, this.form.statusChanges).pipe(
      startWith(null),
      map(() => this.form.getRawValue()),
    ),
    { initialValue: this.form.getRawValue() },
  );

  protected readonly custom = computed(() => this.formValue().allocationModel === 'Custom');
  protected readonly sum = computed(() => {
    const value = this.formValue();
    return roundPercent(this.number(value.needsPercent) + this.number(value.wantsPercent) + this.number(value.futurePercent));
  });
  protected readonly sumValid = computed(() => !this.custom() || percentsSumTo100(
    this.number(this.formValue().needsPercent),
    this.number(this.formValue().wantsPercent),
    this.number(this.formValue().futurePercent),
  ));
  protected readonly canSave = computed(() =>
    this.canUpdate && this.sumValid() && (this.formDirty() || this.groupsDirty()) && !this.saving(),
  );

  ngOnInit(): void {
    this.form.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.formDirty.set(this.form.dirty);
    });
    this.form.controls.privacyMode.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((value) => {
      this.privacy.setEnabled(value);
    });
    this.form.controls.allocationModel.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((model) => {
      this.applyModel(model);
    });
    if (!this.canUpdate) this.form.disable({ emitEvent: false });
    this.reload();
  }

  canDeactivate(): boolean {
    if (!this.form.dirty && !this.groupsDirty()) return true;
    this.discardOpen.set(true);
    return false;
  }

  protected reload(): void {
    this.loading.set(true);
    this.error.set(false);
    this.api.load().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (profile) => {
        this.isDefault.set(profile.isDefault);
        this.form.patchValue({
          emergencyReserveMonths: profile.emergencyReserveMonths,
          emergencyGoalId: profile.emergencyGoalId ?? '',
          targetSavingsRatePercent: String(profile.targetSavingsRatePercent),
          allocationModel: profile.allocationModel,
          needsPercent: String(profile.needsPercent),
          wantsPercent: String(profile.wantsPercent),
          futurePercent: String(profile.futurePercent),
          salaryPayday: String(profile.salaryPayday),
          defaultSimulatorHorizonMonths: String(profile.defaultSimulatorHorizonMonths),
          defaultInvestmentAnnualRatePercent: profile.defaultInvestmentAnnualRatePercent === null ? '' : String(profile.defaultInvestmentAnnualRatePercent),
          privacyMode: profile.privacyMode,
          defaultDashboardMonths: String(profile.defaultDashboardMonths),
          notes: profile.notes ?? '',
        }, { emitEvent: false });
        const next: Record<string, BudgetGroup | ''> = {};
        for (const group of profile.categoryGroups) next[group.categoryId] = group.group;
        this.groups.set(next);
        this.groupsDirty.set(false);
        this.form.markAsPristine();
        this.formDirty.set(false);
        this.applyModel(profile.allocationModel);
        this.loading.set(false);
        this.loadIndicators();
      },
      error: () => {
        this.loading.set(false);
        this.error.set(true);
      },
    });
    if (this.auth.hasPermission(Permission.ExpensesView)) {
      this.categoriesApi.list().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (items) => this.categories.set(items),
        error: () => undefined,
      });
    }
    if (this.auth.hasPermission(Permission.GoalsView)) {
      this.goalsApi.list({ status: GoalListStatus.Active, page: 1, pageSize: 50 }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (page) => this.goalOptions.set(page.items.map((goal) => ({ value: goal.id, label: goal.name }))),
        error: () => undefined,
      });
    }
  }

  protected loadIndicators(): void {
    this.indicatorsLoading.set(true);
    this.indicatorsError.set(false);
    this.api.indicators().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (value) => {
        this.indicators.set(value);
        this.indicatorsLoading.set(false);
      },
      error: () => {
        this.indicatorsError.set(true);
        this.indicatorsLoading.set(false);
      },
    });
  }

  protected onGroup(change: { categoryId: string; group: BudgetGroup | '' }): void {
    this.groups.update((current) => ({ ...current, [change.categoryId]: change.group }));
    this.groupsDirty.set(true);
  }

  protected save(): void {
    if (!this.canSave()) return;
    const value = this.form.getRawValue();
    const rate = value.defaultInvestmentAnnualRatePercent.trim();
    this.saving.set(true);
    this.api.save({
      emergencyReserveMonths: Number(value.emergencyReserveMonths),
      targetSavingsRatePercent: this.number(value.targetSavingsRatePercent),
      allocationModel: value.allocationModel as 'Custom' | 'FiftyThirtyTwenty',
      needsPercent: value.allocationModel === 'Custom' ? this.number(value.needsPercent) : null,
      wantsPercent: value.allocationModel === 'Custom' ? this.number(value.wantsPercent) : null,
      futurePercent: value.allocationModel === 'Custom' ? this.number(value.futurePercent) : null,
      salaryPayday: Number(value.salaryPayday),
      defaultSimulatorHorizonMonths: Number(value.defaultSimulatorHorizonMonths),
      defaultInvestmentAnnualRatePercent: rate === '' ? null : this.number(rate),
      privacyMode: value.privacyMode,
      defaultDashboardMonths: Number(value.defaultDashboardMonths),
      notes: value.notes.trim() || null,
      emergencyGoalId: value.emergencyGoalId || null,
      categoryGroups: Object.entries(this.groups())
        .filter((entry): entry is [string, BudgetGroup] => entry[1] === 'Needs' || entry[1] === 'Wants')
        .map(([categoryId, group]) => ({ categoryId, group })),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.saving.set(false);
        this.groupsDirty.set(false);
        this.form.markAsPristine();
        this.formDirty.set(false);
        this.isDefault.set(false);
        this.toastr.success(this.translate.instant('financialProfile.saved'));
        this.loadIndicators();
      },
      error: (error: unknown) => {
        this.saving.set(false);
        applyServerErrors(this.form, error);
      },
    });
  }

  protected askRestore(): void {
    this.restoreOpen.set(true);
  }

  protected confirmRestore(): void {
    this.restoreOpen.set(false);
    this.api.reset().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.reload();
        this.toastr.success(this.translate.instant('financialProfile.restored'));
      },
    });
  }

  protected confirmDiscard(): void {
    this.discardOpen.set(false);
    this.privacy.revert();
    this.reload();
  }

  private applyModel(model: string): void {
    const fields = [this.form.controls.needsPercent, this.form.controls.wantsPercent, this.form.controls.futurePercent];
    if (!this.canUpdate || model !== 'Custom') {
      if (model !== 'Custom') {
        this.form.patchValue({ needsPercent: '50', wantsPercent: '30', futurePercent: '20' }, { emitEvent: false });
      }
      for (const field of fields) field.disable({ emitEvent: false });
      return;
    }
    for (const field of fields) field.enable({ emitEvent: false });
  }

  private number(value: string | number | null | undefined): number {
    const parsed = Number(String(value ?? '').replace(',', '.'));
    return Number.isFinite(parsed) ? parsed : 0;
  }
}
