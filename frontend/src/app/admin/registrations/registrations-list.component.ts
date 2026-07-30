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

import { RegistrationDetail, RegistrationListItem } from '../models/admin.models';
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
  readonly isExporting = signal(false);
  readonly exportError = signal(false);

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

  exportToExcel(): void {
    if (this.isExporting()) {
      return;
    }
    this.isExporting.set(true);
    this.exportError.set(false);
    this.service.getAllDetails().subscribe({
      next: (details) => {
        this.buildAndDownloadWorkbook(details)
          .catch(() => this.exportError.set(true))
          .finally(() => this.isExporting.set(false));
      },
      error: () => {
        this.exportError.set(true);
        this.isExporting.set(false);
      }
    });
  }

  private async buildAndDownloadWorkbook(details: RegistrationDetail[]): Promise<void> {
    const XLSX = await import('xlsx');

    const header = [
      'ID',
      'Full Name',
      'Mobile Number',
      'WhatsApp Number',
      'Email Address',
      'Occupation',
      'Occupation (Other)',
      'Engagement Types',
      'Engagement (Other)',
      'Referral Source',
      'Referral Source (Other)',
      'Referral Person',
      'Referral Person Mobile',
      'Consent Given',
      'Registered On'
    ];

    const rows = details.map((d) => [
      d.registrationId,
      d.fullName ?? '',
      d.mobileNumber ?? '',
      d.whatsAppNumber ?? '',
      d.emailAddress ?? '',
      d.occupation ?? '',
      d.occupationOther ?? '',
      (d.engagementTypes ?? []).join(', '),
      d.engagementOther ?? '',
      d.referralSource ?? '',
      d.referralSourceOther ?? '',
      d.referralPerson ?? '',
      d.referralPersonMobile ?? '',
      d.consentGiven ? 'Yes' : 'No',
      d.createdDate ? new Date(d.createdDate).toLocaleString() : ''
    ]);

    const worksheet = XLSX.utils.aoa_to_sheet([header, ...rows]);
    worksheet['!cols'] = header.map((_, index) => ({
      wch: Math.max(
        header[index].length,
        ...rows.map((row) => String(row[index] ?? '').length)
      ) + 2
    }));

    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, 'Registrations');

    const stamp = new Date().toISOString().slice(0, 10);
    XLSX.writeFile(workbook, `arise-registrations-${stamp}.xlsx`);
  }
}
