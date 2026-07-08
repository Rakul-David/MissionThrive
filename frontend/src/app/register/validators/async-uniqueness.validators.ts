import { inject } from '@angular/core';
import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { of, timer } from 'rxjs';
import { catchError, map, switchMap, take } from 'rxjs/operators';

import { RegisterService } from '../services/register.service';

export function emailUniquenessValidator(): AsyncValidatorFn {
  const registerService = inject(RegisterService);

  return (control: AbstractControl): ReturnType<AsyncValidatorFn> => {
    if (!control.value || control.invalid) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => registerService.checkEmailExists(control.value)),
      map((response): ValidationErrors | null => (response.exists ? { emailTaken: true } : null)),
      catchError(() => of(null)),
      take(1)
    );
  };
}

export function mobileUniquenessValidator(): AsyncValidatorFn {
  const registerService = inject(RegisterService);

  return (control: AbstractControl): ReturnType<AsyncValidatorFn> => {
    if (!control.value || !/^\d{10}$/.test(control.value)) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => registerService.checkMobileExists(control.value)),
      map((response): ValidationErrors | null => (response.exists ? { mobileTaken: true } : null)),
      catchError(() => of(null)),
      take(1)
    );
  };
}
