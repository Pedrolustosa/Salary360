import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { of, throwError } from 'rxjs';
import { LanguageService } from '../../../../core/i18n/language.service';
import { AlertSeverity } from '../../enums/alert-severity.enum';
import { AlertPreferences } from '../../interfaces/alert-preferences.interface';
import { AlertService } from '../../services/alert.service';
import { AlertPreferencesForm } from './alert-preferences-form';

describe('AlertPreferencesForm', () => {
  let fixture: ComponentFixture<AlertPreferencesForm>;
  const toastr = { success: vi.fn(), info: vi.fn(), warning: vi.fn(), error: vi.fn() };
  const alerts = { savePreferences: vi.fn() };

  interface FormInternals {
    save(): void;
    canDeactivate(): boolean;
    form: { markAsDirty(): void; controls: { dueReminderLeadDays: { errors: Record<string, string> | null } } };
  }

  function form(): FormInternals {
    return fixture.componentInstance as unknown as FormInternals;
  }

  const prefs: AlertPreferences = {
    inAppEnabled: true,
    emailEnabled: false,
    minimumEmailSeverity: AlertSeverity.Warning,
    enabledCategories: 63,
    dueReminderLeadDays: 3,
    language: 'pt-BR',
  };

  beforeEach(async () => {
    vi.clearAllMocks();
    await TestBed.configureTestingModule({
      imports: [AlertPreferencesForm],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        LanguageService,
        { provide: AlertService, useValue: alerts },
        { provide: ToastrService, useValue: toastr },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AlertPreferencesForm);
    fixture.componentRef.setInput('loading', false);
    fixture.componentRef.setInput('error', false);
    fixture.componentRef.setInput('canUpdate', true);
    fixture.componentRef.setInput('preferences', prefs);
    fixture.detectChanges();
  });

  it('should ask before leaving dirty preferences', () => {
    form().form.markAsDirty();
    expect(form().canDeactivate()).toBe(false);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('alerts.preferences.discardTitle');
  });

  it('should send the active language', () => {
    alerts.savePreferences.mockReturnValue(of(prefs));
    form().form.markAsDirty();
    form().save();
    expect(alerts.savePreferences).toHaveBeenCalledWith(expect.objectContaining({ language: 'pt-BR', dueReminderLeadDays: 3 }));
  });

  it('should show the server field error', () => {
    alerts.savePreferences.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 400,
            error: { code: 'validation_failed', errors: { dueReminderLeadDays: ['invalid_lead_days'] } },
          }),
      ),
    );
    form().form.markAsDirty();
    form().save();
    fixture.detectChanges();
    expect(form().form.controls.dueReminderLeadDays.errors?.['serverError']).toBe('invalid_lead_days');
    expect(fixture.nativeElement.textContent).toContain('errors.fields.invalid_lead_days');
  });
});
