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
import { CustomerService } from '../../services/customer.service';
import { Customer } from '../../models/customer.model';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatSlideToggleModule, MatCardModule,
  ],
  templateUrl: './customer-form.component.html',
  styleUrl: './customer-form.component.scss',
})
export class CustomerFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly customerService = inject(CustomerService);
  private readonly notification = inject(NotificationService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  private customerId: number | null = null;

  readonly form = this.fb.group({
    code: ['', [Validators.required, Validators.maxLength(20)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    contactPerson: ['', [Validators.maxLength(100)]],
    email: ['', [Validators.maxLength(200), Validators.email]],
    phone: ['', [Validators.maxLength(20)]],
    address: ['', [Validators.maxLength(500)]],
    city: ['', [Validators.maxLength(100)]],
    country: ['', [Validators.maxLength(100)]],
    creditLimit: [null as number | null, [Validators.min(0)]],
    paymentTerms: ['', [Validators.maxLength(100)]],
    isActive: [true],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEditMode.set(true);
      this.customerId = +id;
      this.form.get('code')?.disable();
      this.loadCustomer(this.customerId);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEditMode() && this.customerId) {
      this.customerService
        .update(this.customerId, {
          name: raw.name!,
          contactPerson: raw.contactPerson || undefined,
          email: raw.email || undefined,
          phone: raw.phone || undefined,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          creditLimit: raw.creditLimit ?? undefined,
          paymentTerms: raw.paymentTerms || undefined,
          isActive: raw.isActive!,
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.notification.success('Customer updated successfully');
            this.router.navigate(['/customers', this.customerId]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to update customer');
          },
        });
    } else {
      this.customerService
        .create({
          code: raw.code!,
          name: raw.name!,
          contactPerson: raw.contactPerson || undefined,
          email: raw.email || undefined,
          phone: raw.phone || undefined,
          address: raw.address || undefined,
          city: raw.city || undefined,
          country: raw.country || undefined,
          creditLimit: raw.creditLimit ?? undefined,
          paymentTerms: raw.paymentTerms || undefined,
        })
        .subscribe({
          next: (result) => {
            this.saving.set(false);
            this.notification.success('Customer created successfully');
            this.router.navigate(['/customers', result.id]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to create customer');
          },
        });
    }
  }

  onCancel(): void {
    if (this.isEditMode() && this.customerId) {
      this.router.navigate(['/customers', this.customerId]);
    } else {
      this.router.navigate(['/customers']);
    }
  }

  private loadCustomer(id: number): void {
    this.loading.set(true);
    this.customerService.getById(id).subscribe({
      next: (customer: Customer) => {
        this.form.patchValue({
          code: customer.code,
          name: customer.name,
          contactPerson: customer.contactPerson ?? '',
          email: customer.email ?? '',
          phone: customer.phone ?? '',
          address: customer.address ?? '',
          city: customer.city ?? '',
          country: customer.country ?? '',
          creditLimit: customer.creditLimit ?? null,
          paymentTerms: customer.paymentTerms ?? '',
          isActive: customer.isActive,
        });
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load customer');
        this.router.navigate(['/customers']);
      },
    });
  }
}
