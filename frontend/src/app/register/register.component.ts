import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, Input, OnInit, Output, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { DigitsOnlyDirective } from './directives/digits-only.directive';
import { OCCUPATION_OPTIONS, ENGAGEMENT_OPTIONS, REFERRAL_SOURCE_OPTIONS, OTHER_OPTION } from './models/registration-options';
import { RegistrationCreateDto, RegistrationResponseDto } from './models/registration.model';
import { RegisterService } from './services/register.service';
import { SuccessDialogComponent } from './success-dialog/success-dialog.component';
import { emailUniquenessValidator, mobileUniquenessValidator } from './validators/async-uniqueness.validators';
import { minSelectedCheckboxes, requiredIfSiblingEquals } from './validators/conditional-required.validators';
import { tenDigitNumberValidator, whatsAppDiffersFromMobileValidator } from './validators/mobile.validators';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatRadioModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogModule,
    MatDividerModule,
    DigitsOnlyDirective
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly registerService = inject(RegisterService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly occupationOptions = OCCUPATION_OPTIONS;
  readonly engagementOptions = ENGAGEMENT_OPTIONS;
  readonly referralSourceOptions = REFERRAL_SOURCE_OPTIONS;
  readonly otherOption = OTHER_OPTION;

  /** When true, the public hero is hidden and success emits an event instead of
   *  showing the dialog + redirect (used by the admin "Add New Registration"). */
  @Input() embedded = false;

  /** Emits the created registration on success (embedded mode). */
  @Output() registered = new EventEmitter<RegistrationResponseDto>();

  isSubmitting = false;

  readonly form = this.fb.group(
    {
      fullName: ['', [Validators.required, Validators.maxLength(200)]],
      mobileNumber: [
        '',
        [Validators.required, tenDigitNumberValidator()],
        [mobileUniquenessValidator()]
      ],
      whatsAppNumber: ['', [tenDigitNumberValidator()]],
      emailAddress: [
        '',
        [Validators.required, Validators.email, Validators.maxLength(250)],
        [emailUniquenessValidator()]
      ],
      occupation: ['', Validators.required],
      occupationOther: ['', [requiredIfSiblingEquals('occupation', OTHER_OPTION)]],
      engagementTypes: this.fb.control<string[]>([], [minSelectedCheckboxes(1)]),
      engagementOther: ['', [requiredIfSiblingEquals('engagementTypes', OTHER_OPTION)]],
      referralSource: ['', Validators.required],
      referralSourceOther: ['', [requiredIfSiblingEquals('referralSource', OTHER_OPTION)]],
      referralPerson: [''],
      referralPersonMobile: ['', [tenDigitNumberValidator()]],
      consentGiven: [false, Validators.requiredTrue]
    },
    {
      validators: [whatsAppDiffersFromMobileValidator('mobileNumber', 'whatsAppNumber')]
    }
  );

  ngOnInit(): void {
    this.form.get('occupation')!.valueChanges.subscribe(() =>
      this.form.get('occupationOther')!.updateValueAndValidity()
    );
    this.form.get('engagementTypes')!.valueChanges.subscribe(() =>
      this.form.get('engagementOther')!.updateValueAndValidity()
    );
    this.form.get('referralSource')!.valueChanges.subscribe(() =>
      this.form.get('referralSourceOther')!.updateValueAndValidity()
    );
  }

  onEngagementToggle(option: string, checked: boolean): void {
    const control = this.form.get('engagementTypes')!;
    const current: string[] = control.value ?? [];
    const updated = checked ? [...current, option] : current.filter((item) => item !== option);
    control.setValue(updated);
    control.markAsTouched();
  }

  isEngagementChecked(option: string): boolean {
    const current: string[] = this.form.get('engagementTypes')!.value ?? [];
    return current.includes(option);
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSubmitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const dto = this.buildDto();

    this.registerService.register(dto).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        this.form.reset({ engagementTypes: [], consentGiven: false });

        if (this.embedded) {
          this.registered.emit(response);
          return;
        }

        this.dialog.open(SuccessDialogComponent, {
          data: { redirectUrl: response.redirectUrl },
          disableClose: true,
          panelClass: 'arise-success-dialog-panel',
          backdropClass: 'arise-dialog-backdrop',
          width: '480px',
          maxWidth: '92vw',
          autoFocus: 'dialog'
        });
      },
      error: (error: HttpErrorResponse) => this.handleSubmitError(error)
    });
  }

  private buildDto(): RegistrationCreateDto {
    const value = this.form.getRawValue();
    return {
      fullName: value.fullName ?? '',
      mobileNumber: value.mobileNumber ?? '',
      whatsAppNumber: value.whatsAppNumber || null,
      emailAddress: value.emailAddress ?? '',
      occupation: value.occupation ?? '',
      occupationOther: value.occupation === OTHER_OPTION ? value.occupationOther : null,
      engagementTypes: value.engagementTypes ?? [],
      engagementOther: (value.engagementTypes ?? []).includes(OTHER_OPTION) ? value.engagementOther : null,
      referralSource: value.referralSource ?? '',
      referralSourceOther: value.referralSource === OTHER_OPTION ? value.referralSourceOther : null,
      referralPerson: value.referralPerson || null,
      referralPersonMobile: value.referralPersonMobile || null,
      consentGiven: value.consentGiven ?? false
    };
  }

  private handleSubmitError(error: HttpErrorResponse): void {
    this.isSubmitting = false;

    const serverErrors = error.error?.errors as Record<string, string[]> | undefined;
    if (error.status === 400 && serverErrors) {
      Object.entries(serverErrors).forEach(([key, messages]) => {
        const controlName = key.charAt(0).toLowerCase() + key.slice(1);
        const control = this.form.get(controlName);
        if (control) {
          control.setErrors({ ...control.errors, serverError: messages[0] });
          control.markAsTouched();
        }
      });
      this.snackBar.open('Please correct the highlighted fields and try again.', 'Dismiss', { duration: 5000 });
      return;
    }

    this.snackBar.open('Something went wrong while submitting your registration. Please try again.', 'Dismiss', {
      duration: 5000
    });
  }
}
