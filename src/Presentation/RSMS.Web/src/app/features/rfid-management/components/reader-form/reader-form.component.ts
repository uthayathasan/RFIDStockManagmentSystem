import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

import { NotificationService } from '../../../../core/services/notification.service';
import { RfidService } from '../../services/rfid.service';
import { RfidReader, ReaderType, READER_TYPE_LABELS } from '../../models/rfid.model';

@Component({
  selector: 'app-reader-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatButtonModule, MatIconModule, MatCardModule,
  ],
  templateUrl: './reader-form.component.html',
  styleUrl: './reader-form.component.scss',
})
export class ReaderFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  private readerId: number | null = null;

  readonly readerTypes = Object.entries(READER_TYPE_LABELS).map(([key, label]) => ({
    value: +key,
    label,
  }));

  readonly form = this.fb.group({
    warehouseId: [null as number | null, [Validators.required, Validators.min(1)]],
    zoneId: [null as number | null],
    readerType: [ReaderType.FixedPortal, [Validators.required]],
    serialNumber: ['', [Validators.required, Validators.maxLength(100)]],
    manufacturer: ['', [Validators.maxLength(100)]],
    model: ['', [Validators.maxLength(100)]],
    ipAddress: ['', [Validators.maxLength(45)]],
    port: [null as number | null, [Validators.min(1), Validators.max(65535)]],
    antennaCount: [1, [Validators.required, Validators.min(1)]],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEditMode.set(true);
      this.readerId = +id;
      this.form.get('serialNumber')?.disable();
      this.form.get('warehouseId')?.disable();
      this.loadReader(this.readerId);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEditMode() && this.readerId) {
      this.rfidService
        .updateReader(this.readerId, {
          zoneId: raw.zoneId || undefined,
          readerType: raw.readerType!,
          manufacturer: raw.manufacturer || undefined,
          model: raw.model || undefined,
          ipAddress: raw.ipAddress || undefined,
          port: raw.port || undefined,
          antennaCount: raw.antennaCount!,
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.notification.success('Reader updated successfully');
            this.router.navigate(['/rfid-management', 'readers', this.readerId]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to update reader');
          },
        });
    } else {
      this.rfidService
        .createReader({
          warehouseId: raw.warehouseId!,
          zoneId: raw.zoneId || undefined,
          readerType: raw.readerType!,
          serialNumber: raw.serialNumber!,
          manufacturer: raw.manufacturer || undefined,
          model: raw.model || undefined,
          ipAddress: raw.ipAddress || undefined,
          port: raw.port || undefined,
          antennaCount: raw.antennaCount!,
        })
        .subscribe({
          next: (result) => {
            this.saving.set(false);
            this.notification.success('Reader created successfully');
            this.router.navigate(['/rfid-management', 'readers', result.id]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to create reader');
          },
        });
    }
  }

  onCancel(): void {
    if (this.isEditMode() && this.readerId) {
      this.router.navigate(['/rfid-management', 'readers', this.readerId]);
    } else {
      this.router.navigate(['/rfid-management', 'readers']);
    }
  }

  private loadReader(id: number): void {
    this.loading.set(true);
    this.rfidService.getReaderById(id).subscribe({
      next: (reader: RfidReader) => {
        this.form.patchValue({
          warehouseId: reader.warehouseId,
          zoneId: reader.zoneId ?? null,
          readerType: reader.readerType,
          serialNumber: reader.serialNumber,
          manufacturer: reader.manufacturer ?? '',
          model: reader.model ?? '',
          ipAddress: reader.ipAddress ?? '',
          port: reader.port ?? null,
          antennaCount: reader.antennaCount,
        });
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load reader');
        this.router.navigate(['/rfid-management', 'readers']);
      },
    });
  }
}
