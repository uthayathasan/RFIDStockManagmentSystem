import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';

import { ProductCategory } from '../../models/product.model';

export interface CategoryDialogData {
  category?: ProductCategory;
  parentCategories: ProductCategory[];
}

@Component({
  selector: 'app-category-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
  ],
  template: `
    <h2 mat-dialog-title>{{ data.category ? 'Edit Category' : 'New Category' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="category-form">
        <mat-form-field appearance="outline">
          <mat-label>Code</mat-label>
          <input matInput formControlName="code" placeholder="e.g. ELEC" />
          @if (form.get('code')?.hasError('required')) {
            <mat-error>Code is required</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Name</mat-label>
          <input matInput formControlName="name" placeholder="e.g. Electronics" />
          @if (form.get('name')?.hasError('required')) {
            <mat-error>Name is required</mat-error>
          }
        </mat-form-field>

        <mat-form-field appearance="outline">
          <mat-label>Parent Category</mat-label>
          <mat-select formControlName="parentCategoryId">
            <mat-option [value]="null">None (Root)</mat-option>
            @for (cat of flatList(); track cat.id) {
              <mat-option [value]="cat.id" [disabled]="cat.id === data.category?.id">
                {{ '—'.repeat(cat.level) }} {{ cat.name }}
              </mat-option>
            }
          </mat-select>
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="dialogRef.close()">Cancel</button>
      <button mat-flat-button color="primary" [disabled]="form.invalid || saving()" (click)="onSave()">
        {{ saving() ? 'Saving...' : 'Save' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .category-form {
      display: flex;
      flex-direction: column;
      min-width: 320px;
      gap: 0;
    }
  `],
})
export class CategoryDialogComponent {
  private readonly fb = inject(FormBuilder);
  readonly dialogRef = inject(MatDialogRef<CategoryDialogComponent>);
  readonly data: CategoryDialogData = inject(MAT_DIALOG_DATA);
  readonly saving = signal(false);

  readonly form = this.fb.group({
    code: [this.data.category?.code ?? '', [Validators.required, Validators.maxLength(20)]],
    name: [this.data.category?.name ?? '', [Validators.required, Validators.maxLength(100)]],
    parentCategoryId: [this.data.category?.parentCategoryId ?? null as number | null],
  });

  readonly flatList = signal(this.flatten(this.data.parentCategories));

  onSave(): void {
    if (this.form.invalid) return;
    this.saving.set(true);
    const value = this.form.getRawValue();
    this.dialogRef.close({
      code: value.code,
      name: value.name,
      parentCategoryId: value.parentCategoryId || undefined,
    });
  }

  private flatten(categories: ProductCategory[], level = 0): { id: number; name: string; level: number }[] {
    const result: { id: number; name: string; level: number }[] = [];
    for (const cat of categories) {
      result.push({ id: cat.id, name: cat.name, level });
      if (cat.subCategories?.length) {
        result.push(...this.flatten(cat.subCategories, level + 1));
      }
    }
    return result;
  }
}
