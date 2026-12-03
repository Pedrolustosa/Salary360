import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, catchError, debounceTime, merge, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { Icon } from '../../../shared/icon';
import { ProgressBar } from '../../../shared/progress-bar/progress-bar';
import { SegmentedControl } from '../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../shared/segmented-control/interfaces/segmented-option.interface';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { categoryColorClasses } from '../../../shared/utils/category-color-classes';
import { AllocationService } from '../../allocations/services/allocation.service';
import { categoryIconName } from '../../../shared/utils/category-icon-name';
import { ContributionDialog } from '../contribution-dialog/contribution-dialog';
import { GoalFormDialog } from '../goal-form-dialog/goal-form-dialog';
import { GoalListStatus } from '../enums/goal-list-status.enum';
import { GoalPace } from '../enums/goal-pace.enum';
import { GoalType } from '../enums/goal-type.enum';
import { GoalListItem } from '../interfaces/goal-list-item.interface';
import { GoalsOverview } from '../interfaces/goals-overview.interface';
import { GoalService } from '../services/goal.service';
import { competenceLabel } from '../../../shared/utils/competence-label';
import { goalPaceClasses } from '../utils/goal-pace-classes';
import { progressPercent } from '../utils/goal-progress';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

const PACE_ORDER: readonly GoalPace[] = [
  GoalPace.Behind,
  GoalPace.OnTrack,
  GoalPace.Ahead,
  GoalPace.Completed,
  GoalPace.Overdue,
];

@Component({
  selector: 'app-goals-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    SegmentedControl,
    StatCard,
    ProgressBar,
    Skeleton,
    ConfirmDialog,
    GoalFormDialog,
    ContributionDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './goals-page.html',
  styleUrl: './goals-page.scss',
})
export class GoalsPage {
  private readonly goals = inject(GoalService);
  private readonly allocations = inject(AllocationService);
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();

  protected readonly StatTone = StatTone;
  protected readonly GoalListStatus = GoalListStatus;
  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;
  protected readonly progressPercent = progressPercent;
  protected readonly paceClasses = goalPaceClasses;

  protected readonly status = signal<GoalListStatus>(GoalListStatus.Active);
  protected readonly typeFilter = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 12;

  protected readonly items = signal<GoalListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly listLoading = signal(true);
  protected readonly listError = signal(false);
  protected readonly overview = signal<GoalsOverview | null>(null);
  protected readonly overviewLoading = signal(true);
  protected readonly overviewError = signal(false);

  protected readonly formOpen = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly contributionOpen = signal(false);
  protected readonly contributionGoal = signal<GoalListItem | null>(null);
  protected readonly contributionPending = signal<number | null>(null);
  protected readonly deleting = signal<GoalListItem | null>(null);

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.GoalsCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.GoalsUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.GoalsDelete));
  protected readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  protected readonly statusOptions: SegmentedOption[] = [
    { value: GoalListStatus.Active, labelKey: 'goals.status.Active' },
    { value: GoalListStatus.Completed, labelKey: 'goals.status.Completed' },
    { value: GoalListStatus.Archived, labelKey: 'goals.status.Archived' },
  ];

  protected readonly typeOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('goals.allTypes') },
    ...Object.values(GoalType).map((type) => ({
      value: type,
      label: this.translate.instant(`goals.type.${type}`),
    })),
  ]);

  protected readonly paceChips = computed(() => {
    const counts = this.overview()?.paceCounts ?? {};
    return PACE_ORDER.map((pace) => ({ pace, count: counts[pace] ?? 0 })).filter((chip) => chip.count > 0);
  });

  protected readonly requiredHint = computed(() => {
    const percent = this.overview()?.requiredPercentOfNet;
    if (percent === null || percent === undefined) return '';
    return this.translate.instant('goals.stats.ofNet', { percent: Math.round(percent) });
  });

  private readonly listQuery = computed(() => ({
    status: this.status(),
    type: (this.typeFilter() || null) as GoalType | null,
    page: this.page(),
    pageSize: this.pageSize,
  }));

  constructor() {
    const changes$ = merge(this.reload$, this.goals.changed$, this.allocations.changed$);

    merge(of(undefined), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.overviewLoading.set(true);
          this.overviewError.set(false);
        }),
        switchMap(() =>
          this.goals.overview().pipe(
            tap((data) => {
              this.overview.set(data);
              this.overviewLoading.set(false);
            }),
            catchError(() => {
              this.overview.set(null);
              this.overviewLoading.set(false);
              this.overviewError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.listQuery), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(() =>
          this.goals.list(this.listQuery()).pipe(
            tap((result) => {
              this.items.set(result.items);
              this.totalCount.set(result.totalCount);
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

  protected money(value: number): string {
    return this.privacy.mask(value);
  }

  protected deadline(goal: GoalListItem): string {
    return competenceLabel(goal.deadlineYear, goal.deadlineMonth, this.language.current());
  }

  protected totalSavedDisplay = computed(() => this.moneyOrDash(this.overview()?.totalSaved));
  protected totalTargetDisplay = computed(() => this.moneyOrDash(this.overview()?.totalTarget));
  protected requiredDisplay = computed(() => this.moneyOrDash(this.overview()?.requiredMonthlyTotal));
  protected plannedDisplay = computed(() => this.moneyOrDash(this.overview()?.plannedThisMonthTotal));
  protected overallPercent = computed(() => progressPercent(this.overview()?.overallProgress));

  protected onStatusChange(value: string): void {
    this.status.set(value as GoalListStatus);
    this.page.set(1);
  }

  protected onTypeFilter(value: string): void {
    this.typeFilter.set(value);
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

  protected openEdit(goal: GoalListItem): void {
    this.editingId.set(goal.id);
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingId.set(null);
  }

  protected openContribution(goal: GoalListItem, pending: number | null = null): void {
    this.contributionGoal.set(goal);
    this.contributionPending.set(pending);
    this.contributionOpen.set(true);
  }

  protected closeContribution(): void {
    this.contributionOpen.set(false);
    this.contributionGoal.set(null);
    this.contributionPending.set(null);
  }

  protected toggleArchive(goal: GoalListItem): void {
    this.goals
      .setArchived(goal.id, !goal.isArchived)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () =>
          this.toastr.success(this.translate.instant(goal.isArchived ? 'toast.goalUnarchived' : 'toast.goalArchived')),
      });
  }

  protected askDelete(goal: GoalListItem): void {
    this.deleting.set(goal);
  }

  protected cancelDelete(): void {
    this.deleting.set(null);
  }

  protected confirmDelete(): void {
    const goal = this.deleting();
    if (!goal) return;
    this.goals
      .delete(goal.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.cancelDelete();
          this.toastr.success(this.translate.instant('toast.goalDeleted'));
          if (result.unlinkedAllocationLines > 0) {
            this.toastr.info(this.translate.instant('toast.goalUnlinked', { count: result.unlinkedAllocationLines }));
          }
        },
        error: () => this.cancelDelete(),
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  private moneyOrDash(value: number | null | undefined): string {
    return value === null || value === undefined ? '—' : this.money(value);
  }
}