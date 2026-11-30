import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { AllocationBar } from './allocation-bar';

describe('AllocationBar', () => {
  let fixture: ComponentFixture<AllocationBar>;

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AllocationBar],
      providers: [provideTranslateService({ fallbackLang: 'pt-BR' })],
    }).compileComponents();
    fixture = TestBed.createComponent(AllocationBar);
  });

  it('should render segment widths from amounts', async () => {
    fixture.componentRef.setInput('reserveAmount', 300);
    fixture.componentRef.setInput('investmentAmount', 200);
    fixture.componentRef.setInput('freeAmount', 100);
    fixture.componentRef.setInput('netAmount', 600);
    fixture.detectChanges();
    await fixture.whenStable();

    const segments = root().querySelectorAll<HTMLElement>('[style*="width"]');
    expect(segments.length).toBeGreaterThanOrEqual(3);
    expect(segments[0].style.width).toBe('50%');
    expect(segments[1].style.width).toBe('33.3333%');
    expect(root().textContent).toContain('dashboard.allocation.reserve');
    expect(root().textContent).toContain('dashboard.allocation.free');
  });

  it('should hide the free legend when free is zero', async () => {
    fixture.componentRef.setInput('reserveAmount', 400);
    fixture.componentRef.setInput('investmentAmount', 100);
    fixture.componentRef.setInput('freeAmount', 0);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(root().textContent).not.toContain('dashboard.allocation.free');
  });
});