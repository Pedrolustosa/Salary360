import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, catchError, debounceTime, map, merge, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfettiPiece } from '../../../layout/interfaces/confetti-piece.interface';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { Icon } from '../../../shared/icon';
import { LineChart } from '../../../shared/line-chart/line-chart';
import { LineChartDataset } from '../../../shared/line-chart/interfaces/line-chart-dataset.interface';
import { ProgressBar } from '../../../shared/progress-bar/progress-bar';
import { Select } from '../../../shared/select/select';
import { SelectOption } from '../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { categoryColorClasses } from '../../../shared/utils/category-color-classes';
import { categoryIconName } from '../../../shared/utils/category-icon-name';
import { ContributionDialog } from '../contribution-dialog/contribution-dialog';
import { GoalFormDialog } from '../goal-form-dialog/goal-form-dialog';
import { ContributionKind } from '../enums/contribution-kind.enum';
import { GoalContribution } from '../interfaces/goal-contribution.interface';
import { GoalDetail } from '../interfaces/goal-detail.interface';
import { GoalService } from '../services/goal.service';
import { competenceLabel } from '../../../shared/utils/competence-label';
import { createGoalConfetti } from '../utils/goal-confetti';
import { goalPaceClasses } from '../utils/goal-pace-classes';
import { progressPercent } from '../utils/goal-progress';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

const CONFETTI_MS = 6000;
const EXPECTED_COLOR = '#94a3b8';

@Component({
  selector: 'app-goal-detail-page',
  imports: [
    FormsModule,
    RouterLink,
    TranslatePipe,
    Icon,
    Select,
    StatCard,
    ProgressBar,
    LineChart,
    Skeleton,
    ConfirmDialog,
    GoalFormDialog,
    ContributionDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './goal-detail-page.html',
  styleUrl: './goal-detail-page.scss',
})
export class GoalDetailPage {
  private readonly goals = inject(GoalService);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private confettiTimer?: ReturnType<typeof setTimeout>;
  private wasCompleted: boolean | null = null;

  protected readonly StatTone = StatTone;
  protected readonly categoryIconName = categoryIconName;
  protected readonly categoryColorClasses = categoryColorClasses;
  protected readonly paceClasses = goalPaceClasses;
  protected readonly ContributionKind = ContributionKind;

  protected readonly goalId = toSignal(this.route.paramMap.pipe(map((params) => params.get('id') ?? '')), {
    initialValue: '',
  });

  protected readonly goal = signal<GoalDetail | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal(false);
  protected readonly notFound = signal(false);

  protected readonly kindFilter = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 10;
  protected readonly contributions = signal<GoalContribution[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly listLoading = signal(true);
  protected readonly listError = signal(false);

  protected readonly formOpen = signal(false);
  protected readonly contributionOpen = signal(false);
  protected readonly editingContribution = signal<GoalContribution | null>(null);
  protected readonly deleteGoalOpen = signal(false);
  protected readonly deletingContribution = signal<GoalContribution | null>(null);
  protected readonly confetti = signal<ConfettiPiece[]>([]);

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.GoalsCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.GoalsUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.GoalsDelete));
  protected readonly canEditContributions = computed(() => this.canUpdate() && this.goal()?.isArchived === false);
  protected readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));

  protected readonly kindOptions = computed<SelectOption[]>(() => [
    { value: '', label: this.translate.instant('goals.allKinds') },
    { value: ContributionKind.Deposit, label: this.translate.instant('goals.kind.Deposit') },
    { value: ContributionKind.Withdrawal, label: this.translate.instant('goals.kind.Withdrawal') },
  ]);

  protected readonly percent = computed(() => progressPercent(this.goal()?.progress));

  protected readonly deadlineLabel = computed(() => {
    const goal = this.goal();
    return goal ? competenceLabel(goal.deadlineYear, goal.deadlineMonth, this.language.current()) : '';
  });

  protected readonly estimateLabel = computed(() => {
    const goal = this.goal();
    if (!goal) return '';
    if (goal.isCompleted) return this.translate.instant('goals.estimate.completed');
    const projection = goal.projection;
    if (!projection.hasProjection || projection.estimatedYear === null || projection.estimatedMonth === null) {
      return this.translate.instant('goals.estimate.none');
    }
    return this.translate.instant('goals.estimate.on', {
      date: competenceLabel(projection.estimatedYear, projection.estimatedMonth, this.language.current()),
    });
  });

  protected readonly averageLabel = computed(() => {
    const average = this.goal()?.projection.averageNetContribution;
    if (average === null || average === undefined) return '';
    return this.translate.instant('goals.estimate.average', { amount: this.money(average) });
  });

  protected readonly chartLabels = computed(() =>
    (this.goal()?.series ?? []).map((point) => competenceLabel(point.year, point.month, this.language.current())),
  );

  protected readonly chartDatasets = computed<LineChartDataset[]>(() => {
    const goal = this.goal();
    if (!goal) return [];
    return [
      {
        label: this.translate.instant('goals.chart.saved'),
        data: goal.series.map((point) => point.savedAmount),
        color: categoryColorClasses(goal.colorKey).chart,
      },
      {
        label: this.translate.instant('goals.chart.expected'),
        data: goal.series.map((point) => point.expectedAmount),
        color: EXPECTED_COLOR,
        borderDash: [6, 4],
      },
    ];
  });

  protected readonly yFormatter = (value: number): string => this.privacy.mask(value);

  private readonly contributionsQuery = computed(() => ({
    kind: (this.kindFilter() || null) as ContributionKind | null,
    page: this.page(),
    pageSize: this.pageSize,
  }));

  constructor() {
    merge(toObservable(this.goalId), this.reload$, this.goals.changed$)
      .pipe(
        debounceTime(100),
        tap(() => this.error.set(false)),
        switchMap(() => {
          const id = this.goalId();
          if (!id) return of(null);
          return this.goals.get(id).pipe(
            tap((goal) => this.onGoalLoaded(goal)),
            catchError((failure: unknown) => {
              this.goal.set(null);
              this.loading.set(false);
              this.notFound.set(failure instanceof HttpErrorResponse && failure.status === 404);
              this.error.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    merge(toObservable(this.contributionsQuery), toObservable(this.goalId), this.reload$, this.goals.changed$)
      .pipe(
        debounceTime(100),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(() => {
          const id = this.goalId();
          if (!id) return of(null);
          return this.goals.listContributions(id, this.contributionsQuery()).pipe(
            tap((result) => {
              this.contributions.set(result.items);
              this.totalCount.set(result.totalCount);
              this.listLoading.set(false);
            }),
            catchError(() => {
              this.contributions.set([]);
              this.totalCount.set(0);
              this.listLoading.set(false);
              this.listError.set(true);
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    this.destroyRef.onDestroy(() => clearTimeout(this.confettiTimer));
  }

  protected money(value: number): string {
    return this.privacy.mask(value);
  }

  protected competence(year: number, month: number): string {
    return competenceLabel(year, month, this.language.current());
  }

  protected onKindFilter(value: string): void {
    this.kindFilter.set(value);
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

  protected openContribution(): void {
    this.editingContribution.set(null);
    this.contributionOpen.set(true);
  }

  protected openEditContribution(contribution: GoalContribution): void {
    this.editingContribution.set(contribution);
    this.contributionOpen.set(true);
  }

  protected closeContribution(): void {
    this.contributionOpen.set(false);
    this.editingContribution.set(null);
  }

  protected askDeleteContribution(contribution: GoalContribution): void {
    this.deletingContribution.set(contribution);
  }

  protected cancelDeleteContribution(): void {
    this.deletingContribution.set(null);
  }

  protected confirmDeleteContribution(): void {
    const contribution = this.deletingContribution();
    const goal = this.goal();
    if (!contribution || !goal) return;
    this.goals
      .deleteContribution(goal.id, contribution.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDeleteContribution();
          this.toastr.success(this.translate.instant('toast.contributionDeleted'));
        },
        error: () => this.cancelDeleteContribution(),
      });
  }

  protected toggleArchive(): void {
    const goal = this.goal();
    if (!goal) return;
    this.goals
      .setArchived(goal.id, !goal.isArchived)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () =>
          this.toastr.success(this.translate.instant(goal.isArchived ? 'toast.goalUnarchived' : 'toast.goalArchived')),
      });
  }

  protected askDeleteGoal(): void {
    this.deleteGoalOpen.set(true);
  }

  protected cancelDeleteGoal(): void {
    this.deleteGoalOpen.set(false);
  }

  protected confirmDeleteGoal(): void {
    const goal = this.goal();
    if (!goal) return;
    this.goals
      .delete(goal.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          this.deleteGoalOpen.set(false);
          this.toastr.success(this.translate.instant('toast.goalDeleted'));
          if (result.unlinkedAllocationLines > 0) {
            this.toastr.info(this.translate.instant('toast.goalUnlinked', { count: result.unlinkedAllocationLines }));
          }
          void this.router.navigate(['/goals']);
        },
        error: () => this.deleteGoalOpen.set(false),
      });
  }

  protected retry(): void {
    this.reload$.next();
  }

  private onGoalLoaded(goal: GoalDetail): void {
    this.goal.set(goal);
    this.loading.set(false);
    this.notFound.set(false);
    if (this.wasCompleted === false && goal.isCompleted) this.celebrate();
    this.wasCompleted = goal.isCompleted;
  }

  private celebrate(): void {
    this.confetti.set(createGoalConfetti());
    clearTimeout(this.confettiTimer);
    this.confettiTimer = setTimeout(() => this.confetti.set([]), CONFETTI_MS);
  }
}