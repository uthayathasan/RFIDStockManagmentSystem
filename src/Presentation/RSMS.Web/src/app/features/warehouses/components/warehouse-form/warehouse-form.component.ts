import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatCardModule } from '@angular/material/card';

import { NotificationService } from '../../../../core/services/notification.service';
import { WarehouseService } from '../../services/warehouse.service';
import { Warehouse } from '../../models/warehouse.model';

@Component({
  selector: 'app-warehouse-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatSlideToggleModule, MatCardModule,
  ],
  templateUrl: './warehouse-form.component.html',
  styleUrl: './warehouse-form.component.scss',
})
export class WarehouseFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly warehouseService = inject(WarehouseService);
  private readonly notification = inject(NotificationService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  private warehouseId: number | null = null;

  readonly form = this.fb.group({
    code: ['', [Validators.required, Validators.maxLength(20)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    address: ['', [Validators.maxLength(500)]],
    city: ['', [Validators.maxLength(100)]],
    country: ['', [Validators.maxLength(100)]],
    capacity: [1000, [Validators.required, Validators.min(1)]],
    managerName: ['', [Validators.maxLength(100)]],
    contactPhone: ['', [Validators.maxLength(20)]],
    isActive: [true],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEditMode.set(true);
      this.warehouseId = +id;
      this.form.get('code')?.disable();
      this.loadWarehouse(this.warehouseId);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEditMode() && this.warehouseId) {
      this.warehouseService
        .update(this.warehouseId, {
          name: raw.name!,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          capacity: raw.capacity!,
          managerName: raw.managerName || undefined,
          contactPhone: raw.contactPhone || undefined,
          isActive: raw.isActive!,
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.notification.success('Warehouse updated successfully');
            this.router.navigate(['/warehouses', this.warehouseId]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to update warehouse');
          },
        });
    } else {
      this.warehouseService
        .create({
          code: raw.code!,
          name: raw.name!,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          capacity: raw.capacity!,
          managerName: raw.managerName || undefined,
          contactPhone: raw.contactPhone || undefined,
        })
        .subscribe({
          next: (result) => {
            this.saving.set(false);
            this.notification.success('Warehouse created successfully');
            this.router.navigate(['/warehouses', result.id]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to create warehouse');
          },
        });
    }
  }

  onCancel(): void {
    if (this.isEditMode() && this.warehouseId) {
      this.router.navigate(['/warehouses', this.warehouseId]);
    } else {
      this.router.navigate(['/warehouses']);
    }
  }

  private loadWarehouse(id: number): void {
    this.loading.set(true);
    this.warehouseService.getById(id).subscribe({
      next: (warehouse: Warehouse) => {
        this.form.patchValue({
          code: warehouse.code,
          name: warehouse.name,
          address: warehouse.address ?? '',
          city: warehouse.city ?? '',
          country: warehouse.country ?? '',
          capacity: warehouse.capacity,
          managerName: warehouse.managerName ?? '',
          contactPhone: warehouse.contactPhone ?? '',
          isActive: warehouse.isActive,
        });
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load warehouse');
        this.router.navigate(['/warehouses']);
      },
    });
  }
}
