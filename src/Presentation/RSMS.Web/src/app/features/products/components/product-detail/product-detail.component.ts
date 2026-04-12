import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';
import { MatDividerModule } from '@angular/material/divider';
import { MatDialog } from '@angular/material/dialog';

import { NotificationService } from '../../../../core/services/notification.service';
import { ProductService } from '../../services/product.service';
import { Product, ProductStockLevel } from '../../models/product.model';
import { ConfirmDialogComponent, ConfirmDialogData } from '../confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatChipsModule,
    MatTableModule,
    MatDividerModule,
  ],
  templateUrl: './product-detail.component.html',
  styleUrl: './product-detail.component.scss',
})
export class ProductDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productService = inject(ProductService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  readonly product = signal<Product | null>(null);
  readonly stockLevels = signal<ProductStockLevel[]>([]);
  readonly loading = signal(true);
  private productId!: number;

  readonly stockColumns = ['warehouseName', 'zoneName', 'locationCode', 'quantityOnHand', 'quantityReserved', 'quantityAvailable'];

  ngOnInit(): void {
    this.productId = +this.route.snapshot.paramMap.get('id')!;
    this.loadProduct();
  }

  onEdit(): void {
    this.router.navigate(['/products', this.productId, 'edit']);
  }

  onDelete(): void {
    const prod = this.product();
    if (!prod) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Product',
        message: `Are you sure you want to delete "${prod.name}" (${prod.sku})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.productService.delete(this.productId).subscribe({
          next: () => {
            this.notification.success('Product deleted successfully');
            this.router.navigate(['/products']);
          },
          error: () => this.notification.error('Failed to delete product'),
        });
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/products']);
  }

  loadStockLevels(): void {
    this.productService.getStockLevels(this.productId).subscribe({
      next: (levels) => this.stockLevels.set(levels),
      error: () => this.notification.error('Failed to load stock levels'),
    });
  }

  get totalOnHand(): number {
    return this.stockLevels().reduce((sum, s) => sum + s.quantityOnHand, 0);
  }

  get totalReserved(): number {
    return this.stockLevels().reduce((sum, s) => sum + s.quantityReserved, 0);
  }

  get totalAvailable(): number {
    return this.stockLevels().reduce((sum, s) => sum + s.quantityAvailable, 0);
  }

  private loadProduct(): void {
    this.productService.getById(this.productId).subscribe({
      next: (product) => {
        this.product.set(product);
        this.loading.set(false);
        this.loadStockLevels();
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Product not found');
        this.router.navigate(['/products']);
      },
    });
  }
}
