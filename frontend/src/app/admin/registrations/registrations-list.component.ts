import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, ViewChild, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';

import { RegistrationListItem } from '../models/admin.models';
import { AdminRegistrationsService } from '../services/admin-registrations.service';

@Component({
  selector: 'app-registrations-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatTableModule,
    MatSortModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './registrations-list.component.html',
  styleUrl: './registrations-list.component.scss'
})
export class RegistrationsListComponent implements AfterViewInit {
  private readonly service = inject(AdminRegistrationsService);
  private readonly router = inject(Router);

  readonly displayedColumns = ['fullName', 'mobileNumber', 'emailAddress', 'occupation', 'createdDate', 'actions'];
  readonly dataSource = new MatTableDataSource<RegistrationListItem>([]);

  readonly isLoading = signal(true);
  readonly loadError = signal(false);
  readonly total = signal(0);

  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor() {
    this.load();
  }

  ngAfterViewInit(): void {
    this.dataSource.sort = this.sort;
    this.dataSource.paginator = this.paginator;
  }

  load(): void {
    this.isLoading.set(true);
    this.loadError.set(false);
    this.service.getAll().subscribe({
      next: (items) => {
        this.dataSource.data = items;
        this.total.set(items.length);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.loadError.set(true);
      }
    });
  }

  applyFilter(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.dataSource.filter = value.trim().toLowerCase();
    this.total.set(this.dataSource.filteredData.length);
    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  view(row: RegistrationListItem): void {
    this.router.navigate(['/admin/registrations', row.registrationId]);
  }
}
