import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';

import { NotificationService } from '../../../../core/services/notification.service';
import { SupplierService } from '../../services/supplier.service';
import { Supplier } from '../../models/supplier.model';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-supplier-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule],
  templateUrl: './supplier-detail.component.html',
  styleUrl: './supplier-detail.component.scss',
})
export class SupplierDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly supplierService = inject(SupplierService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  readonly supplier = signal<Supplier | null>(null);
  readonly loading = signal(true);
  private supplierId!: number;

  ngOnInit(): void {
    this.supplierId = +this.route.snapshot.paramMap.get('id')!;
    this.loadSupplier();
  }

  onEdit(): void {
    this.router.navigate(['/suppliers', this.supplierId, 'edit']);
  }

  onDelete(): void {
    const sup = this.supplier();
    if (!sup) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Supplier',
        message: `Are you sure you want to delete "${sup.name}" (${sup.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.supplierService.delete(this.supplierId).subscribe({
          next: () => {
            this.notification.success('Supplier deleted successfully');
            this.router.navigate(['/suppliers']);
          },
          error: () => this.notification.error('Failed to delete supplier'),
        });
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/suppliers']);
  }

  private loadSupplier(): void {
    this.supplierService.getById(this.supplierId).subscribe({
      next: (supplier) => {
        this.supplier.set(supplier);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Supplier not found');
        this.router.navigate(['/suppliers']);
      },
    });
  }
}
