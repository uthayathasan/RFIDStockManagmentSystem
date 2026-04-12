import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';

import { Zone, ZONE_TYPE_LABELS } from '../../models/warehouse.model';

export interface ZoneDialogData {
  zone?: Zone;
}

@Component({
  selector: 'app-zone-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatSlideToggleModule,
  ],
  template: `
    <h2 mat-dialog-title>{{ data.zone ? 'Edit Zone' : 'Add Zone' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="zone-form">
        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Zone Code</mat-label>
          <input matInput formControlName="zoneCode" placeholder="e.g. REC-01">
          @if (form.get('zoneCode')?.hasError('required')) { <mat-error>Required</mat-error> }
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Zone Type</mat-label>
          <mat-select formControlName="zoneType">
            @for (entry of zoneTypes; track entry.value) {
              <mat-option [value]="entry.value">{{ entry.label }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Capacity</mat-label>
          <input matInput formControlName="capacity" type="number">
          @if (form.get('capacity')?.hasError('min')) { <mat-error>Must be positive</mat-error> }
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Description</mat-label>
          <input matInput formControlName="description">
        </mat-form-field>

        @if (data.zone) {
          <mat-slide-toggle formControlName="isActive">Active</mat-slide-toggle>
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="dialogRef.close()">Cancel</button>
      <button mat-flat-button color="primary" (click)="onSave()" [disabled]="form.invalid">
        {{ data.zone ? 'Update' : 'Create' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`.zone-form { display: flex; flex-direction: column; gap: 0.25rem; min-width: 360px; }`],
})
export class ZoneDialogComponent {
  readonly dialogRef = inject(MatDialogRef<ZoneDialogComponent>);
  readonly data: ZoneDialogData = inject(MAT_DIALOG_DATA);
  private readonly fb = inject(FormBuilder);

  readonly zoneTypes = Object.entries(ZONE_TYPE_LABELS).map(([value, label]) => ({
    value: +value,
    label,
  }));

  readonly form = this.fb.group({
    zoneCode: [this.data.zone?.zoneCode ?? '', [Validators.required, Validators.maxLength(20)]],
    zoneType: [this.data.zone?.zoneType ?? 0, [Validators.required]],
    capacity: [this.data.zone?.capacity ?? 100, [Validators.required, Validators.min(1)]],
    description: [this.data.zone?.description ?? ''],
    isActive: [this.data.zone?.isActive ?? true],
  });

  onSave(): void {
    if (this.form.invalid) return;
    this.dialogRef.close(this.form.getRawValue());
  }
}
