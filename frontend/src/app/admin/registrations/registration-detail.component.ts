import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { RegistrationDetail } from '../models/admin.models';
import { AdminRegistrationsService } from '../services/admin-registrations.service';

@Component({
  selector: 'app-registration-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './registration-detail.component.html',
  styleUrl: './registration-detail.component.scss'
})
export class RegistrationDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly service = inject(AdminRegistrationsService);

  readonly registration = signal<RegistrationDetail | null>(null);
  readonly isLoading = signal(true);
  readonly loadError = signal(false);

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.load(id);
  }

  load(id: number): void {
    this.isLoading.set(true);
    this.loadError.set(false);
    this.service.getById(id).subscribe({
      next: (detail) => {
        this.registration.set(detail);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.loadError.set(true);
      }
    });
  }
}
