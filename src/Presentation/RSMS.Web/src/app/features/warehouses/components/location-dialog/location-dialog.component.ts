import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';

import { Location, LOCATION_TYPE_LABELS } from '../../models/warehouse.model';

export interface LocationDialogData {
  location?: Location;
}

@Component({
  selector: 'app-location-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatSlideToggleModule,
  ],
  template: `
    <h2 mat-dialog-title>{{ data.location ? 'Edit Location' : 'Add Location' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="location-form">
        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Location Code</mat-label>
          <input matInput formControlName="locationCode" placeholder="e.g. A-01-03-02">
          @if (form.get('locationCode')?.hasError('required')) { <mat-error>Required</mat-error> }
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Location Type</mat-label>
          <mat-select formControlName="locationType">
            @for (entry of locationTypes; track entry.value) {
              <mat-option [value]="entry.value">{{ entry.label }}</mat-option>
            }
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" subscriptSizing="dynamic">
          <mat-label>Max Capacity</mat-label>
          <input matInput formControlName="maxCapacity" type="number">
          @if (form.get('maxCapacity')?.hasError('min')) { <mat-error>Must be positive</mat-error> }
        </mat-form-field>

        @if (data.location) {
          <mat-slide-toggle formControlName="isActive">Active</mat-slide-toggle>
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="dialogRef.close()">Cancel</button>
      <button mat-flat-button color="primary" (click)="onSave()" [disabled]="form.invalid">
        {{ data.location ? 'Update' : 'Create' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`.location-form { display: flex; flex-direction: column; gap: 0.25rem; min-width: 360px; }`],
})
export class LocationDialogComponent {
  readonly dialogRef = inject(MatDialogRef<LocationDialogComponent>);
  readonly data: LocationDialogData = inject(MAT_DIALOG_DATA);
  private readonly fb = inject(FormBuilder);

  readonly locationTypes = Object.entries(LOCATION_TYPE_LABELS).map(([value, label]) => ({
    value: +value,
    label,
  }));

  readonly form = this.fb.group({
    locationCode: [this.data.location?.locationCode ?? '', [Validators.required, Validators.maxLength(50)]],
    locationType: [this.data.location?.locationType ?? 0, [Validators.required]],
    maxCapacity: [this.data.location?.maxCapacity ?? 50, [Validators.required, Validators.min(1)]],
    isActive: [this.data.location?.isActive ?? true],
  });

  onSave(): void {
    if (this.form.invalid) return;
    this.dialogRef.close(this.form.getRawValue());
  }
}
