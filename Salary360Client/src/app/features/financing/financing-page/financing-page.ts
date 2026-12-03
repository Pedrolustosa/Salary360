import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subject, catchError, debounceTime, map, merge, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { Permission } from '../../../core/auth/enums/permission.enum';
import { LanguageService } from '../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';
import { Icon } from '../../../shared/icon';
import { Skeleton } from '../../../shared/skeleton/skeleton';
import { StatCard } from '../../../shared/stat-card/stat-card';
import { StatTone } from '../../../shared/stat-card/enums/stat-tone.enum';
import { FinancingPlanFormDialog } from '../financing-plan-form-dialog/financing-plan-form-dialog';
import { FinancingPlanStatus } from '../enums/financing-plan-status.enum';
import { FinancingOverview } from '../interfaces/financing-overview.interface';
import { FinancingPlanListItem } from '../interfaces/financing-plan-list-item.interface';
import { SimulateFinancingRequest } from '../interfaces/simulate-financing-request.interface';
import { FinancingService } from '../services/financing.service';
import { PrivacyModeService } from '../../../core/privacy/privacy-mode.service';

@Component({
  selector: 'app-financing-page',
  imports: [
    RouterLink,
    TranslatePipe,
    Icon,
    StatCard,
    Skeleton,
    ConfirmDialog,
    FinancingPlanFormDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './financing-page.html',
  styleUrl: './financing-page.scss',
})
export class FinancingPage {
  private readonly financing = inject(FinancingService);
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);
  private readonly privacy = inject(PrivacyModeService);
  private readonly translate = inject(TranslateService);
  private readonly toastr = inject(ToastrService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();

  protected readonly StatTone = StatTone;
  protected readonly FinancingPlanStatus = FinancingPlanStatus;

  protected readonly items = signal<FinancingPlanListItem[]>([]);
  protected readonly listLoading = signal(true);
  protected readonly listError = signal(false);
  protected readonly overview = signal<FinancingOverview | null>(null);
  protected readonly overviewLoading = signal(true);
  protected readonly overviewError = signal(false);

  protected readonly formOpen = signal(false);
  protected readonly editingId = signal<string | null>(null);
  protected readonly formDraft = signal<SimulateFinancingRequest | null>(null);
  protected readonly deleting = signal<FinancingPlanListItem | null>(null);

  protected readonly canCreate = computed(() => this.auth.hasPermission(Permission.FinancingCreate));
  protected readonly canUpdate = computed(() => this.auth.hasPermission(Permission.FinancingUpdate));
  protected readonly canDelete = computed(() => this.auth.hasPermission(Permission.FinancingDelete));

  protected readonly planningCount = computed(
    () => this.items().filter((item) => item.status === FinancingPlanStatus.Planning).length,
  );

  private readonly createQuery = toSignal(
    this.route.queryParamMap.pipe(map((params) => params.get('create') === '1')),
    { initialValue: false },
  );

  constructor() {
    const changes$ = merge(this.reload$, this.financing.changed$);

    merge(of(undefined), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.overviewLoading.set(true);
          this.overviewError.set(false);
        }),
        switchMap(() =>
          this.financing.overview().pipe(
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

    merge(of(undefined), changes$)
      .pipe(
        debounceTime(200),
        tap(() => {
          this.listLoading.set(true);
          this.listError.set(false);
        }),
        switchMap(() =>
          this.financing.listPlans().pipe(
            tap((result) => {
              this.items.set(result);
              this.listLoading.set(false);
            }),
            catchError(() => {
              this.items.set([]);
              this.listLoading.set(false);
              this.listError.set(true);
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    effect(() => {
      if (!this.createQuery() || !this.canCreate() || this.formOpen()) return;
      this.openCreateFromDraft();
    });
  }

  protected money(value: number | null | undefined): string {
    if (value === null || value === undefined) return '—';
    return this.privacy.mask(value);
  }

  protected outstandingDisplay = computed(() => this.money(this.overview()?.totalOutstandingBalance));
  protected nextInstallmentsDisplay = computed(() => this.money(this.overview()?.nextInstallmentsTotal));
  protected percentOfNetDisplay = computed(() => {
    const percent = this.overview()?.percentOfNetSalary;
    if (percent === null || percent === undefined) return '—';
    return `${percent.toFixed(1)}%`;
  });
  protected percentHint = computed(() => {
    const net = this.overview()?.netSalary;
    if (net === null || net === undefined) return '';
    return this.translate.instant('financing.stats.ofNet', { amount: this.money(net) });
  });

  protected openCreate(): void {
    this.editingId.set(null);
    this.formDraft.set(null);
    this.formOpen.set(true);
  }

  protected openCreateFromDraft(): void {
    this.editingId.set(null);
    this.formDraft.set(this.financing.draft());
    this.formOpen.set(true);
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {},
      replaceUrl: true,
    });
  }

  protected openEdit(plan: FinancingPlanListItem): void {
    this.editingId.set(plan.id);
    this.formDraft.set(null);
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingId.set(null);
    this.formDraft.set(null);
  }

  protected askDelete(plan: FinancingPlanListItem): void {
    this.deleting.set(plan);
  }

  protected cancelDelete(): void {
    this.deleting.set(null);
  }

  protected confirmDelete(): void {
    const plan = this.deleting();
    if (!plan) return;
    this.financing
      .deletePlan(plan.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cancelDelete();
          this.toastr.success(this.translate.instant('toast.financingPlanDeleted'));
        },
        error: () => this.cancelDelete(),
      });
  }

  protected retry(): void {
    this.reload$.next();
  }
}
