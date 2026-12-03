import { Pipe, PipeTransform, inject } from '@angular/core';
import { PrivacyModeService } from '../../core/privacy/privacy-mode.service';

@Pipe({
  name: 'privacyMoney',
  pure: false,
})
export class PrivacyMoneyPipe implements PipeTransform {
  private readonly privacy = inject(PrivacyModeService);

  transform(value: number | null | undefined): string {
    return this.privacy.mask(value);
  }
}
