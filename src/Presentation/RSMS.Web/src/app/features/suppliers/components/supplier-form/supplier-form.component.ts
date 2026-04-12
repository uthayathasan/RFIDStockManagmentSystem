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
import { SupplierService } from '../../services/supplier.service';
import { Supplier } from '../../models/supplier.model';

@Component({
  selector: 'app-supplier-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSlideToggleModule,
    MatCardModule,
  ],
  templateUrl: './supplier-form.component.html',
  styleUrl: './supplier-form.component.scss',
})
export class SupplierFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly supplierService = inject(SupplierService);
  private readonly notification = inject(NotificationService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  private supplierId: number | null = null;

  readonly form = this.fb.group({
    code: ['', [Validators.required, Validators.maxLength(20)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    contactPerson: ['', [Validators.maxLength(100)]],
    email: ['', [Validators.maxLength(200), Validators.email]],
    phone: ['', [Validators.maxLength(20)]],
    address: ['', [Validators.maxLength(500)]],
    city: ['', [Validators.maxLength(100)]],
    country: ['', [Validators.maxLength(100)]],
    taxId: ['', [Validators.maxLength(50)]],
    paymentTerms: ['', [Validators.maxLength(100)]],
    leadTimeDays: [null as number | null, [Validators.min(1)]],
    rating: [null as number | null, [Validators.min(0), Validators.max(5)]],
    isActive: [true],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEditMode.set(true);
      this.supplierId = +id;
      this.form.get('code')?.disable();
      this.loadSupplier(this.supplierId);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEditMode() && this.supplierId) {
      this.supplierService
        .update(this.supplierId, {
          name: raw.name!,
          contactPerson: raw.contactPerson || undefined,
          email: raw.email || undefined,
          phone: raw.phone || undefined,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          taxId: raw.taxId || undefined,
          paymentTerms: raw.paymentTerms || undefined,
          leadTimeDays: raw.leadTimeDays || undefined,
          rating: raw.rating ?? undefined,
          isActive: raw.isActive!,
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.notification.success('Supplier updated successfully');
            this.router.navigate(['/suppliers', this.supplierId]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to update supplier');
          },
        });
    } else {
      this.supplierService
        .create({
          code: raw.code!,
          name: raw.name!,
          contactPerson: raw.contactPerson || undefined,
          email: raw.email || undefined,
          phone: raw.phone || undefined,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          taxId: raw.taxId || undefined,
          paymentTerms: raw.paymentTerms || undefined,
          leadTimeDays: raw.leadTimeDays || undefined,
          rating: raw.rating ?? undefined,
        })
        .subscribe({
          next: (result) => {
            this.saving.set(false);
            this.notification.success('Supplier created successfully');
            this.router.navigate(['/suppliers', result.id]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to create supplier');
          },
        });
    }
  }

  onCancel(): void {
    if (this.isEditMode() && this.supplierId) {
      this.router.navigate(['/suppliers', this.supplierId]);
    } else {
      this.router.navigate(['/suppliers']);
    }
  }

  private loadSupplier(id: number): void {
    this.loading.set(true);
    this.supplierService.getById(id).subscribe({
      next: (supplier: Supplier) => {
        this.form.patchValue({
          code: supplier.code,
          name: supplier.name,
          contactPerson: supplier.contactPerson ?? '',
          email: supplier.email ?? '',
          phone: supplier.phone ?? '',
          address: supplier.address ?? '',
          city: supplier.city ?? '',
          country: supplier.country ?? '',
          taxId: supplier.taxId ?? '',
          paymentTerms: supplier.paymentTerms ?? '',
          leadTimeDays: supplier.leadTimeDays ?? null,
          rating: supplier.rating ?? null,
          isActive: supplier.isActive,
        });
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load supplier');
        this.router.navigate(['/suppliers']);
      },
    });
  }
}
