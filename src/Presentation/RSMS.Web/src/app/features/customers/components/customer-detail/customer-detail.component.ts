import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';

import { NotificationService } from '../../../../core/services/notification.service';
import { CustomerService } from '../../services/customer.service';
import { Customer } from '../../models/customer.model';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-customer-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, CurrencyPipe, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule],
  templateUrl: './customer-detail.component.html',
  styleUrl: './customer-detail.component.scss',
})
export class CustomerDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly customerService = inject(CustomerService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  readonly customer = signal<Customer | null>(null);
  readonly loading = signal(true);
  private customerId!: number;

  ngOnInit(): void {
    this.customerId = +this.route.snapshot.paramMap.get('id')!;
    this.loadCustomer();
  }

  onEdit(): void {
    this.router.navigate(['/customers', this.customerId, 'edit']);
  }

  onDelete(): void {
    const cust = this.customer();
    if (!cust) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Customer',
        message: `Are you sure you want to delete "${cust.name}" (${cust.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.customerService.delete(this.customerId).subscribe({
          next: () => {
            this.notification.success('Customer deleted successfully');
            this.router.navigate(['/customers']);
          },
          error: () => this.notification.error('Failed to delete customer'),
        });
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/customers']);
  }

  private loadCustomer(): void {
    this.customerService.getById(this.customerId).subscribe({
      next: (customer) => {
        this.customer.set(customer);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Customer not found');
        this.router.navigate(['/customers']);
      },
    });
  }
}
