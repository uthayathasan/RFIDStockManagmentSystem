import { Injectable, inject } from '@angular/core';
import { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly snackBar = inject(MatSnackBar);

  success(message: string): void {
    this.show(message, 'snack-success');
  }

  info(message: string): void {
    this.show(message, 'snack-info');
  }

  warning(message: string): void {
    this.show(message, 'snack-warning');
  }

  error(message: string): void {
    this.show(message, 'snack-error', 6000);
  }

  private show(message: string, panelClass: string, duration = 4000): void {
    const config: MatSnackBarConfig = {
      duration,
      horizontalPosition: 'right',
      verticalPosition: 'top',
      panelClass: [panelClass],
    };
    this.snackBar.open(message, 'Dismiss', config);
  }
}
