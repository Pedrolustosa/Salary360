import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { ExpenseCategoryListItem } from '../../../expenses/interfaces/expense-category-list-item.interface';
import { BudgetGroup } from '../../enums/budget-group';
import { SegmentedControl } from '../../../../shared/segmented-control/segmented-control';
import { SegmentedOption } from '../../../../shared/segmented-control/interfaces/segmented-option.interface';

@Component({
  selector: 'app-profile-category-groups',
  imports: [TranslatePipe, SegmentedControl, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile-category-groups.html',
  styleUrl: './profile-category-groups.scss',
  host: { class: 'flex min-h-0 flex-1 flex-col' },
})
export class ProfileCategoryGroups {
  readonly categories = input.required<ExpenseCategoryListItem[]>();
  readonly groups = input.required<Record<string, BudgetGroup | ''>>();
  readonly readonly = input(false);
  readonly groupChange = output<{ categoryId: string; group: BudgetGroup | '' }>();

  protected readonly query = signal('');
  protected readonly options: SegmentedOption[] = [
    { value: '', labelKey: 'financialProfile.groups.none' },
    { value: 'Needs', labelKey: 'financialProfile.groups.Needs' },
    { value: 'Wants', labelKey: 'financialProfile.groups.Wants' },
  ];

  protected readonly visible = computed(() => {
    const term = this.query().trim().toLowerCase();
    return this.categories().filter((category) => (category.name ?? category.systemKey ?? '').toLowerCase().includes(term));
  });

  protected readonly unclassified = computed(() =>
    this.categories().filter((category) => !this.groups()[category.id]).length,
  );

  protected label(category: ExpenseCategoryListItem): string {
    return category.name ?? category.systemKey ?? '';
  }

  protected onGroup(categoryId: string, group: string): void {
    if (this.readonly()) return;
    this.groupChange.emit({ categoryId, group: group as BudgetGroup | '' });
  }
}
