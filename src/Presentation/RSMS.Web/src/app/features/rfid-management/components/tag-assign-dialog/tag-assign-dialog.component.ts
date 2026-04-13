import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AssignTagRequest } from '../../models/rfid.model';

export interface TagAssignDialogData {
  epc: string;
}

@Component({
  selector: 'app-tag-assign-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule,
    MatFormFieldModule, MatInputModule, MatButtonModule,
  ],
  template: `
    <h2 mat-dialog-title>Assign Tag</h2>
    <mat-dialog-content>
      <p class="epc-label">EPC: <strong>{{ data.epc }}</strong></p>
      <form [formGroup]="form" class="form-grid">
        <mat-form-field appearance="outline">
          <mat-label>Product ID</mat-label>
          <input matInput formControlName="productId" type="number">
          @if (form.get('productId')?.hasError('required')) {
            <mat-error>Product ID is required</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Serial Number</mat-label>
          <input matInput formControlName="serialNumber">
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Batch Number</mat-label>
          <input matInput formControlName="batchNumber">
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-flat-button color="primary" (click)="onSubmit()" [disabled]="form.invalid">Assign</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .epc-label { margin-bottom: 1rem; color: #6c757d; font-size: 0.875rem; }
    .form-grid { display: flex; flex-direction: column; gap: 0.25rem; min-width: 380px; }
  `],
})
export class TagAssignDialogComponent {
  readonly data = inject<TagAssignDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<TagAssignDialogComponent>);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.group({
    productId: [null as number | null, [Validators.required, Validators.min(1)]],
    serialNumber: [''],
    batchNumber: [''],
  });

  onSubmit(): void {
    if (this.form.invalid) return;
    const raw = this.form.getRawValue();
    this.dialogRef.close({
      epc: this.data.epc,
      productId: raw.productId!,
      serialNumber: raw.serialNumber || undefined,
      batchNumber: raw.batchNumber || undefined,
    } as AssignTagRequest);
  }
}
