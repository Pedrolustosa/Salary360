import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProgressBar } from './progress-bar';

describe('ProgressBar', () => {
  let fixture: ComponentFixture<ProgressBar>;

  function element(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  function fill(): HTMLElement {
    return element().querySelector<HTMLElement>('.bar') as HTMLElement;
  }

  beforeEach(() => {
    fixture = TestBed.createComponent(ProgressBar);
  });

  it('should expose progressbar semantics', async () => {
    fixture.componentRef.setInput('percent', 42.4);
    fixture.componentRef.setInput('ariaLabel', 'Trip');
    await fixture.whenStable();

    const bar = element().querySelector('[role="progressbar"]');
    expect(bar?.getAttribute('aria-valuenow')).toBe('42');
    expect(bar?.getAttribute('aria-label')).toBe('Trip');
    expect(element().textContent).toContain('42%');
  });

  it('should cap the displayed percent at 100', async () => {
    fixture.componentRef.setInput('percent', 180);
    await fixture.whenStable();

    expect(fill().style.width).toBe('100%');
    expect(element().textContent).toContain('100%');
  });

  it('should not go below zero', async () => {
    fixture.componentRef.setInput('percent', -20);
    await fixture.whenStable();

    expect(fill().style.width).toBe('0%');
  });

  it('should hide the label when requested', async () => {
    fixture.componentRef.setInput('percent', 30);
    fixture.componentRef.setInput('showLabel', false);
    await fixture.whenStable();

    expect(element().textContent).not.toContain('%');
  });
});
