import { Directive, HostListener, ElementRef, inject } from '@angular/core';
import { NgControl } from '@angular/forms';

/**
 * Restricts an input to numeric characters only. Strips any non-digit
 * on input (covers typing, paste, and autofill) and keeps the reactive
 * form control value in sync.
 */
@Directive({
  selector: '[appDigitsOnly]',
  standalone: true
})
export class DigitsOnlyDirective {
  private readonly el = inject(ElementRef<HTMLInputElement>);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input', ['$event'])
  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const cleaned = input.value.replace(/\D/g, '');
    if (cleaned !== input.value) {
      input.value = cleaned;
      if (this.ngControl?.control) {
        this.ngControl.control.setValue(cleaned);
      }
    }
  }
}
