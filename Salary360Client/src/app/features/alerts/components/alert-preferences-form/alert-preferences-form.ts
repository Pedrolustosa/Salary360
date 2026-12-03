import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { CanDeactivateComponent } from '../../../../core/forms/interfaces/can-deactivate-component.interface';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { LanguageService } from '../../../../core/i18n/language.service';
import { ConfirmDialog } from '../../../../shared/confirm-dialog/confirm-dialog';
import { FieldError } from '../../../../shared/field-error/field-error';
import { LeadDaysControl } from '../../../../shared/lead-days-control/lead-days-control';
import { Select } from '../../../../shared/select/select';
import { SelectOption } from '../../../../shared/select/interfaces/select-option.interface';
import { Skeleton } from '../../../../shared/skeleton/skeleton';
import { Spinner } from '../../../../shared/spinner';
import { ToggleSwitch } from '../../../../shared/toggle-switch/toggle-switch';
import { AlertCategoriesFlag } from '../../enums/alert-categories-flag.enum';
import { AlertCategory } from '../../enums/alert-category.enum';
import { AlertSeverity } from '../../enums/alert-severity.enum';
import { AlertPreferences, SaveAlertPreferencesRequest } from '../../interfaces/alert-preferences.interface';
import { AlertService } from '../../services/alert.service';
import {
  ALERT_CATEGORY_ORDER,
  isAlertCategoryEnabled,
  setAlertCategoryEnabled,
} from '../../utils/alert-category-flags';

@Component({
  selector: 'app-alert-preferences-form',
  imports: [
    FormsModule,
    ReactiveFormsModule,
    TranslatePipe,
    ToggleSwitch,
    Select,
    FieldError,
    LeadDaysControl,
    Skeleton,
    Spinner,
    ConfirmDialog,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alert-preferences-form.html',
  styleUrl: './alert-preferences-form.scss',
})
export class AlertPreferencesForm implements CanDeactivateComponent {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly translate = inject(TranslateService);
  private readonly language = inject(LanguageService);
  private readonly toastr = inject(ToastrService);
  private readonly alerts = inject(AlertService);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = input(false);
  readonly error = input(false);
  readonly canUpdate = input(false);
  readonly preferences = input<AlertPreferences | null>(null);

  readonly retry = output<void>();
  readonly saved = output<AlertPreferences>();

  protected readonly AlertCategory = AlertCategory;
  protected readonly categories = ALERT_CATEGORY_ORDER;
  protected readonly discardOpen = signal(false);
  protected readonly saving = signal(false);
  protected readonly categoryFlags = signal(AlertCategoriesFlag.All);

  protected readonly severityOptions = signal<SelectOption[]>([]);

  protected readonly form = this.fb.group({
    inAppEnabled: true,
    emailEnabled: false,
    minimumEmailSeverity: AlertSeverity.Warning,
    dueReminderLeadDays: 3,
  });

  constructor() {
    effect(() => {
      this.language.current();
      this.severityOptions.set([
        { value: AlertSeverity.Info, label: this.translate.instant('alerts.severity.Info') },
        { value: AlertSeverity.Warning, label: this.translate.instant('alerts.severity.Warning') },
        { value: AlertSeverity.Critical, label: this.translate.instant('alerts.severity.Critical') },
      ]);
    });

    effect(() => {
      const prefs = this.preferences();
      if (!prefs) return;
      this.categoryFlags.set(prefs.enabledCategories);
      this.form.patchValue(
        {
          inAppEnabled: prefs.inAppEnabled,
          emailEnabled: prefs.emailEnabled,
          minimumEmailSeverity: prefs.minimumEmailSeverity,
          dueReminderLeadDays: prefs.dueReminderLeadDays,
        },
        { emitEvent: false },
      );
      this.form.markAsPristine();
    });

    effect(() => {
      if (this.canUpdate()) this.form.enable({ emitEvent: false });
      else this.form.disable({ emitEvent: false });
    });
  }

  canDeactivate(): boolean {
    if (!this.form.dirty && !this.categoriesDirty()) return true;
    this.discardOpen.set(true);
    return false;
  }

  protected categoryEnabled(category: AlertCategory): boolean {
    return isAlertCategoryEnabled(this.categoryFlags(), category);
  }

  protected toggleCategory(category: AlertCategory, enabled: boolean): void {
    if (!this.canUpdate()) return;
    const next = setAlertCategoryEnabled(this.categoryFlags(), category, enabled);
    this.categoryFlags.set(next);
    this.form.markAsDirty();
  }

  protected save(): void {
    if (!this.canUpdate() || this.saving() || this.form.invalid) return;
    const value = this.form.getRawValue();
    const body: SaveAlertPreferencesRequest = {
      inAppEnabled: value.inAppEnabled,
      emailEnabled: value.emailEnabled,
      minimumEmailSeverity: value.minimumEmailSeverity,
      dueReminderLeadDays: value.dueReminderLeadDays,
      enabledCategories: this.categoryFlags(),
      language: this.language.current(),
    };
    this.saving.set(true);
    this.alerts
      .savePreferences(body)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (saved) => {
          this.saving.set(false);
          this.form.markAsPristine();
          this.toastr.success(this.translate.instant('alerts.preferences.saved'));
          this.saved.emit(saved);
        },
        error: (error: unknown) => {
          this.saving.set(false);
          applyServerErrors(this.form, error);
        },
      });
  }

  protected discardConfirmed(): void {
    this.discardOpen.set(false);
    const prefs = this.preferences();
    if (prefs) {
      this.categoryFlags.set(prefs.enabledCategories);
      this.form.patchValue(
        {
          inAppEnabled: prefs.inAppEnabled,
          emailEnabled: prefs.emailEnabled,
          minimumEmailSeverity: prefs.minimumEmailSeverity,
          dueReminderLeadDays: prefs.dueReminderLeadDays,
        },
        { emitEvent: false },
      );
    }
    this.form.markAsPristine();
  }

  protected discardCancelled(): void {
    this.discardOpen.set(false);
  }

  protected canSave(): boolean {
    return this.form.dirty || this.categoriesDirty();
  }

  private categoriesDirty(): boolean {
    const prefs = this.preferences();
    if (!prefs) return false;
    return prefs.enabledCategories !== this.categoryFlags();
  }
}