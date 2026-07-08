import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function requiredIfSiblingEquals(siblingControlName: string, expectedValue: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const sibling = control.parent?.get(siblingControlName);
    if (!sibling) {
      return null;
    }

    const siblingMatches = Array.isArray(sibling.value)
      ? sibling.value.includes(expectedValue)
      : sibling.value === expectedValue;

    return siblingMatches && !control.value ? { required: true } : null;
  };
}

export function minSelectedCheckboxes(min = 1): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    return Array.isArray(value) && value.length >= min ? null : { minSelection: true };
  };
}
