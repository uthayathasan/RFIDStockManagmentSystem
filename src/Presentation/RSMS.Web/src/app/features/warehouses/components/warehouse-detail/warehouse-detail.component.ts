import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule } from '@angular/material/table';
import { MatDialog } from '@angular/material/dialog';

import { NotificationService } from '../../../../core/services/notification.service';
import { WarehouseService } from '../../services/warehouse.service';
import { Warehouse, Zone, Location, ZONE_TYPE_LABELS, LOCATION_TYPE_LABELS } from '../../models/warehouse.model';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../products/components/confirm-dialog/confirm-dialog.component';
import { ZoneDialogComponent, ZoneDialogData } from '../zone-dialog/zone-dialog.component';
import { LocationDialogComponent, LocationDialogData } from '../location-dialog/location-dialog.component';

@Component({
  selector: 'app-warehouse-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule, MatCardModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatTabsModule, MatTableModule,
  ],
  templateUrl: './warehouse-detail.component.html',
  styleUrl: './warehouse-detail.component.scss',
})
export class WarehouseDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly warehouseService = inject(WarehouseService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  readonly warehouse = signal<Warehouse | null>(null);
  readonly zones = signal<Zone[]>([]);
  readonly locations = signal<Location[]>([]);
  readonly loading = signal(true);
  readonly selectedZone = signal<Zone | null>(null);
  private warehouseId!: number;

  readonly zoneColumns = ['zoneCode', 'zoneType', 'capacity', 'locationCount', 'isActive', 'actions'];
  readonly locationColumns = ['locationCode', 'locationType', 'maxCapacity', 'isActive', 'actions'];
  readonly zoneTypeLabels = ZONE_TYPE_LABELS;
  readonly locationTypeLabels = LOCATION_TYPE_LABELS;

  ngOnInit(): void {
    this.warehouseId = +this.route.snapshot.paramMap.get('id')!;
    this.loadWarehouse();
  }

  onEdit(): void {
    this.router.navigate(['/warehouses', this.warehouseId, 'edit']);
  }

  onDelete(): void {
    const wh = this.warehouse();
    if (!wh) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Warehouse',
        message: `Are you sure you want to delete "${wh.name}" (${wh.code})?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.warehouseService.delete(this.warehouseId).subscribe({
          next: () => {
            this.notification.success('Warehouse deleted successfully');
            this.router.navigate(['/warehouses']);
          },
          error: () => this.notification.error('Failed to delete warehouse'),
        });
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/warehouses']);
  }

  // ── Zone management ────────────────────────────────

  onAddZone(): void {
    const dialogRef = this.dialog.open(ZoneDialogComponent, {
      data: {} as ZoneDialogData,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.warehouseService.createZone(this.warehouseId, result).subscribe({
          next: () => {
            this.notification.success('Zone created');
            this.loadZones();
          },
          error: () => this.notification.error('Failed to create zone'),
        });
      }
    });
  }

  onEditZone(zone: Zone): void {
    const dialogRef = this.dialog.open(ZoneDialogComponent, {
      data: { zone } as ZoneDialogData,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.warehouseService.updateZone(this.warehouseId, zone.id, result).subscribe({
          next: () => {
            this.notification.success('Zone updated');
            this.loadZones();
          },
          error: () => this.notification.error('Failed to update zone'),
        });
      }
    });
  }

  onDeleteZone(zone: Zone): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Zone',
        message: `Are you sure you want to delete zone "${zone.zoneCode}"?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.warehouseService.deleteZone(this.warehouseId, zone.id).subscribe({
          next: () => {
            this.notification.success('Zone deleted');
            if (this.selectedZone()?.id === zone.id) {
              this.selectedZone.set(null);
              this.locations.set([]);
            }
            this.loadZones();
          },
          error: () => this.notification.error('Failed to delete zone'),
        });
      }
    });
  }

  onSelectZone(zone: Zone): void {
    this.selectedZone.set(zone);
    this.loadLocations(zone.id);
  }

  // ── Location management ────────────────────────────

  onAddLocation(): void {
    const zone = this.selectedZone();
    if (!zone) return;

    const dialogRef = this.dialog.open(LocationDialogComponent, {
      data: {} as LocationDialogData,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.warehouseService.createLocation(this.warehouseId, zone.id, result).subscribe({
          next: () => {
            this.notification.success('Location created');
            this.loadLocations(zone.id);
            this.loadZones();
          },
          error: () => this.notification.error('Failed to create location'),
        });
      }
    });
  }

  onEditLocation(location: Location): void {
    const zone = this.selectedZone();
    if (!zone) return;

    const dialogRef = this.dialog.open(LocationDialogComponent, {
      data: { location } as LocationDialogData,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.warehouseService.updateLocation(this.warehouseId, zone.id, location.id, result).subscribe({
          next: () => {
            this.notification.success('Location updated');
            this.loadLocations(zone.id);
          },
          error: () => this.notification.error('Failed to update location'),
        });
      }
    });
  }

  onDeleteLocation(location: Location): void {
    const zone = this.selectedZone();
    if (!zone) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Location',
        message: `Are you sure you want to delete location "${location.locationCode}"?`,
        confirmText: 'Delete',
        confirmColor: 'warn',
      } as ConfirmDialogData,
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.warehouseService.deleteLocation(this.warehouseId, zone.id, location.id).subscribe({
          next: () => {
            this.notification.success('Location deleted');
            this.loadLocations(zone.id);
            this.loadZones();
          },
          error: () => this.notification.error('Failed to delete location'),
        });
      }
    });
  }

  private loadWarehouse(): void {
    this.warehouseService.getById(this.warehouseId).subscribe({
      next: (warehouse) => {
        this.warehouse.set(warehouse);
        this.loading.set(false);
        this.loadZones();
      },
      error: () => {
        this.loading.set(false);
        this.notification.error('Warehouse not found');
        this.router.navigate(['/warehouses']);
      },
    });
  }

  private loadZones(): void {
    this.warehouseService.getZones(this.warehouseId).subscribe({
      next: (zones) => this.zones.set(zones),
      error: () => this.notification.error('Failed to load zones'),
    });
  }

  private loadLocations(zoneId: number): void {
    this.warehouseService.getLocations(this.warehouseId, zoneId).subscribe({
      next: (locations) => this.locations.set(locations),
      error: () => this.notification.error('Failed to load locations'),
    });
  }
}
