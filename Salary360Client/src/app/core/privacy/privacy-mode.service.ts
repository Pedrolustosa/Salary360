import { Injectable, inject, signal } from '@angular/core';
import { formatMoney } from '../format/money';
import { LanguageService } from '../i18n/language.service';

const MASK = '••••';

@Injectable({ providedIn: 'root' })
export class PrivacyModeService {
  private readonly language = inject(LanguageService);
  readonly enabled = signal(false);
  private persisted = false;

  mask(value: number | null | undefined, empty = ''): string {
    if (value === null || value === undefined || !Number.isFinite(value)) return empty;
    if (this.enabled()) return MASK;
    return formatMoney(value, this.language.current()) || empty;
  }

  setEnabled(value: boolean): void {
    this.enabled.set(value);
  }

  commit(value: boolean): void {
    this.persisted = value;
    this.enabled.set(value);
  }

  revert(): void {
    this.enabled.set(this.persisted);
  }
}
