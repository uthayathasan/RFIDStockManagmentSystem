import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';

import { NotificationService } from '../../../../core/services/notification.service';
import { ProductService } from '../../services/product.service';
import { Product, ProductCategory } from '../../models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatSlideToggleModule,
    MatCardModule,
    MatDividerModule,
  ],
  templateUrl: './product-form.component.html',
  styleUrl: './product-form.component.scss',
})
export class ProductFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productService = inject(ProductService);
  private readonly notification = inject(NotificationService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly categories = signal<ProductCategory[]>([]);
  private productId: number | null = null;

  readonly form = this.fb.group({
    sku: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(1000)]],
    categoryId: [null as number | null],
    subCategory: ['', [Validators.maxLength(100)]],
    brand: ['', [Validators.maxLength(100)]],
    unitOfMeasure: ['', [Validators.maxLength(20)]],
    unitPrice: [0, [Validators.required, Validators.min(0)]],
    costPrice: [0, [Validators.required, Validators.min(0)]],
    weight: [null as number | null, [Validators.min(0)]],
    dimensionLength: [null as number | null, [Validators.min(0)]],
    dimensionWidth: [null as number | null, [Validators.min(0)]],
    dimensionHeight: [null as number | null, [Validators.min(0)]],
    dimensionUnit: [''],
    reorderLevel: [0, [Validators.required, Validators.min(0)]],
    reorderQuantity: [0, [Validators.required, Validators.min(0)]],
    leadTimeDays: [null as number | null, [Validators.min(1)]],
    isActive: [true],
    imageUrl: ['', [Validators.maxLength(500)]],
    barcode: ['', [Validators.maxLength(50)]],
  });

  ngOnInit(): void {
    this.loadCategories();

    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEditMode.set(true);
      this.productId = +id;
      this.form.get('sku')?.disable();
      this.loadProduct(this.productId);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    if (this.isEditMode() && this.productId) {
      this.productService
        .update(this.productId, {
          name: raw.name!,
          description: raw.description || undefined,
          categoryId: raw.categoryId || undefined,
          subCategory: raw.subCategory || undefined,
          brand: raw.brand || undefined,
          unitOfMeasure: raw.unitOfMeasure || undefined,
          unitPrice: raw.unitPrice!,
          costPrice: raw.costPrice!,
          weight: raw.weight || undefined,
          dimensionLength: raw.dimensionLength || undefined,
          dimensionWidth: raw.dimensionWidth || undefined,
          dimensionHeight: raw.dimensionHeight || undefined,
          dimensionUnit: raw.dimensionUnit || undefined,
          reorderLevel: raw.reorderLevel!,
          reorderQuantity: raw.reorderQuantity!,
          leadTimeDays: raw.leadTimeDays || undefined,
          isActive: raw.isActive!,
          imageUrl: raw.imageUrl || undefined,
          barcode: raw.barcode || undefined,
        })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.notification.success('Product updated successfully');
            this.router.navigate(['/products', this.productId]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to update product');
          },
        });
    } else {
      this.productService
        .create({
          sku: raw.sku!,
          name: raw.name!,
          description: raw.description || undefined,
          categoryId: raw.categoryId || undefined,
          subCategory: raw.subCategory || undefined,
          brand: raw.brand || undefined,
          unitOfMeasure: raw.unitOfMeasure || undefined,
          unitPrice: raw.unitPrice!,
          costPrice: raw.costPrice!,
          weight: raw.weight || undefined,
          dimensionLength: raw.dimensionLength || undefined,
          dimensionWidth: raw.dimensionWidth || undefined,
          dimensionHeight: raw.dimensionHeight || undefined,
          dimensionUnit: raw.dimensionUnit || undefined,
          reorderLevel: raw.reorderLevel!,
          reorderQuantity: raw.reorderQuantity!,
          leadTimeDays: raw.leadTimeDays || undefined,
          imageUrl: raw.imageUrl || undefined,
          barcode: raw.barcode || undefined,
        })
        .subscribe({
          next: (result) => {
            this.saving.set(false);
            this.notification.success('Product created successfully');
            this.router.navigate(['/products', result.id]);
          },
          error: () => {
            this.saving.set(false);
            this.notification.error('Failed to create product');
          },
        });
    }
  }

  onCancel(): void {
    if (this.isEditMode() && this.productId) {
      this.router.navigate(['/products', this.productId]);
    } else {
      this.router.navigate(['/products']);
    }
  }

  flattenCategories(categories: ProductCategory[]): { id: number; name: string; level: number }[] {
    const result: { id: number; name: string; level: number }[] = [];
    const flatten = (cats: ProductCategory[], level: number) => {
      for (const cat of cats) {
        result.push({ id: cat.id, name: cat.name, level });
        if (cat.subCategories?.length) {
          flatten(cat.subCategories, level + 1);
        }
      }
    };
    flatten(categories, 0);
    return result;
  }

  private loadProduct(id: number): void {
    this.loading.set(true);
    this.productService.getById(id).subscribe({
      next: (product: Product) => {
        this.form.patchValue({
          sku: product.sku,
          name: product.name,
          description: product.description ?? '',
          categoryId: product.categoryId ?? null,
          subCategory: product.subCategory ?? '',
          brand: product.brand ?? '',
          unitOfMeasure: product.unitOfMeasure ?? '',
          unitPrice: product.unitPrice,
          costPrice: product.costPrice,
          weight: product.weight ?? null,
          dimensionLength: product.dimensionLength ?? null,
          dimensionWidth: product.dimensionWidth ?? null,
          dimensionHeight: product.dimensionHeight ?? null,
          dimensionUnit: product.dimensionUnit ?? '',
          reorderLevel: product.reorderLevel,
          reorderQuantity: product.reorderQuantity,
          leadTimeDays: product.leadTimeDays ?? null,
          isActive: product.isActive,
          imageUrl: product.imageUrl ?? '',
          barcode: product.barcode ?? '',
        });
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Failed to load product');
        this.router.navigate(['/products']);
      },
    });
  }

  private loadCategories(): void {
    this.productService.getCategories().subscribe({
      next: (categories) => this.categories.set(categories),
    });
  }
}
