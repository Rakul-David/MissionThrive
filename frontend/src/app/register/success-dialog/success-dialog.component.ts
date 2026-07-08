import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

export interface SuccessDialogData {
  redirectUrl: string;
}

@Component({
  selector: 'app-success-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule, MatIconModule],
  templateUrl: './success-dialog.component.html',
  styleUrl: './success-dialog.component.scss'
})
export class SuccessDialogComponent {
  private readonly dialogRef = inject(MatDialogRef<SuccessDialogComponent>);
  protected readonly data = inject<SuccessDialogData>(MAT_DIALOG_DATA);

  onOk(): void {
    this.dialogRef.close();
    if (this.data.redirectUrl) {
      window.location.href = this.data.redirectUrl;
    }
  }
}
