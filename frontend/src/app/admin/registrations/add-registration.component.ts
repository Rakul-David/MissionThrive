import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';

import { RegisterComponent } from '../../register/register.component';

@Component({
  selector: 'app-add-registration',
  standalone: true,
  imports: [RouterLink, MatButtonModule, MatIconModule, RegisterComponent],
  templateUrl: './add-registration.component.html',
  styleUrl: './add-registration.component.scss'
})
export class AddRegistrationComponent {
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);

  onRegistered(): void {
    this.snackBar.open('Registration created successfully.', 'Dismiss', { duration: 4000 });
    this.router.navigate(['/admin/registrations']);
  }
}
