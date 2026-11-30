import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../../../core/auth/auth.service';
import { Permission } from '../../../../core/auth/enums/permission.enum';
import { competenceLabel } from '../../../../shared/utils/competence-label';
import { LanguageService } from '../../../../core/i18n/language.service';
import { Icon } from '../../../../shared/icon';
import { MonthYearPicker } from '../../../../shared/month-year-picker/month-year-picker';
import { MonthYearValue } from '../../../../shared/month-year-picker/interfaces/month-year-value.interface';

@Component({
  selector: 'app-dashboard-header',
  imports: [FormsModule, RouterLink, TranslatePipe, Icon, MonthYearPicker],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard-header.html',
  styleUrl: './dashboard-header.scss',
})
export class DashboardHeader {
  private readonly auth = inject(AuthService);
  private readonly language = inject(LanguageService);

  readonly competence = input.required<MonthYearValue>();
  readonly pickerValue = input.required<MonthYearValue>();

  readonly prev = output<void>();
  readonly next = output<void>();
  readonly currentMonth = output<void>();
  readonly competencePick = output<MonthYearValue>();

  protected readonly label = computed(() =>
    competenceLabel(this.competence().year, this.competence().month, this.language.current()),
  );

  protected readonly canCreateSalary = computed(() => this.auth.hasPermission(Permission.SalariesCreate));
  protected readonly canCreateExpense = computed(() => this.auth.hasPermission(Permission.ExpensesCreate));
  protected readonly canCreateInvestment = computed(() => this.auth.hasPermission(Permission.InvestmentsCreate));
  protected readonly canViewFinancing = computed(() => this.auth.hasPermission(Permission.FinancingView));

  protected onPicker(value: MonthYearValue): void {
    this.competencePick.emit(value);
  }
}