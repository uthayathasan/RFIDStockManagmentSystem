import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

import { NotificationService } from '../../../../core/services/notification.service';
import { RfidService } from '../../services/rfid.service';
import { TagType, TAG_TYPE_LABELS } from '../../models/rfid.model';

@Component({
  selector: 'app-tag-register',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatButtonModule, MatIconModule, MatCardModule,
  ],
  templateUrl: './tag-register.component.html',
  styleUrl: './tag-register.component.scss',
})
export class TagRegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);
  private readonly rfidService = inject(RfidService);
  private readonly notification = inject(NotificationService);

  readonly saving = signal(false);

  readonly tagTypes = Object.entries(TAG_TYPE_LABELS).map(([key, label]) => ({
    value: +key,
    label,
  }));

  readonly form = this.fb.group({
    epc: ['', [Validators.required, Validators.maxLength(128)]],
    tid: ['', [Validators.maxLength(128)]],
    tagType: [TagType.Passive, [Validators.required]],
  });

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();

    this.rfidService.registerTag({
      epc: raw.epc!,
      tid: raw.tid || undefined,
      tagType: raw.tagType!,
    }).subscribe({
      next: () => {
        this.saving.set(false);
        this.notification.success('Tag registered successfully');
        this.router.navigate(['/rfid-management', 'tags']);
      },
      error: () => {
        this.saving.set(false);
        this.notification.error('Failed to register tag');
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/rfid-management', 'tags']);
  }
}
