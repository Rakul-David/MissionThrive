import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function tenDigitNumberValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value) {
      return null;
    }
    return /^\d{10}$/.test(value) ? null : { tenDigitNumber: true };
  };
}

export function whatsAppDiffersFromMobileValidator(mobileControlName: string, whatsAppControlName: string): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const mobile = group.get(mobileControlName)?.value;
    const whatsApp = group.get(whatsAppControlName)?.value;
    const whatsAppControl = group.get(whatsAppControlName);

    if (!whatsApp || !mobile || whatsApp !== mobile) {
      if (whatsAppControl?.hasError('sameAsMobile')) {
        const errors = { ...whatsAppControl.errors };
        delete errors['sameAsMobile'];
        whatsAppControl.setErrors(Object.keys(errors).length ? errors : null);
      }
      return null;
    }

    whatsAppControl?.setErrors({ ...whatsAppControl.errors, sameAsMobile: true });
    return null;
  };
}
