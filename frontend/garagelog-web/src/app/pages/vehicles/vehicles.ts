import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Vehicle, VehiclePayload } from '../../models/api-models';
import { ApiClient } from '../../services/api-client';
import { MaintenanceDialog } from './maintenance-dialog';

@Component({
  selector: 'app-vehicles',
  imports: [CommonModule, ReactiveFormsModule, MaintenanceDialog],
  templateUrl: './vehicles.html',
  styleUrl: './vehicles.scss'
})
export class Vehicles {
  private readonly api = inject(ApiClient);
  private readonly formBuilder = inject(FormBuilder);

  readonly vehicles = signal<Vehicle[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly deleting = signal(false);
  readonly error = signal('');
  readonly feedback = signal('');
  readonly dialogOpen = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly vehicleToDelete = signal<Vehicle | null>(null);
  readonly maintenanceVehicle = signal<Vehicle | null>(null);
  readonly form = this.formBuilder.nonNullable.group({
    make: ['', [Validators.required, Validators.maxLength(100)]],
    model: ['', [Validators.required, Validators.maxLength(100)]],
    year: [new Date().getFullYear(), [Validators.required, Validators.min(1886), Validators.max(2100)]],
    currentMileage: [0, [Validators.required, Validators.min(0)]]
  });

  constructor() {
    this.loadVehicles();
  }

  loadVehicles(): void {
    this.loading.set(true);
    this.error.set('');
    this.api.getVehicles()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (vehicles) => this.vehicles.set(vehicles),
        error: (error: unknown) => this.error.set(this.getErrorMessage(error))
      });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form.reset({
      make: '',
      model: '',
      year: new Date().getFullYear(),
      currentMileage: 0
    });
    this.feedback.set('');
    this.dialogOpen.set(true);
  }

  openEdit(vehicle: Vehicle): void {
    this.editingId.set(vehicle.id);
    this.form.reset({
      make: vehicle.make,
      model: vehicle.model,
      year: vehicle.year,
      currentMileage: vehicle.currentMileage
    });
    this.feedback.set('');
    this.dialogOpen.set(true);
  }

  closeDialog(): void {
    if (!this.saving()) {
      this.dialogOpen.set(false);
    }
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload: VehiclePayload = this.form.getRawValue();
    const editingId = this.editingId();
    this.saving.set(true);
    this.error.set('');

    const request = editingId
      ? this.api.updateVehicle(editingId, payload)
      : this.api.createVehicle(payload);

    request.pipe(finalize(() => this.saving.set(false))).subscribe({
      next: (vehicle) => {
        this.vehicles.update((items) => editingId
          ? items.map((item) => item.id === vehicle.id ? vehicle : item)
          : [...items, vehicle]);
        this.dialogOpen.set(false);
      },
      error: (error: unknown) => this.error.set(this.getErrorMessage(error))
    });
  }

  askDelete(vehicle: Vehicle): void {
    this.vehicleToDelete.set(vehicle);
  }

  cancelDelete(): void {
    if (!this.deleting()) {
      this.vehicleToDelete.set(null);
    }
  }

  openMaintenance(vehicle: Vehicle): void {
    this.maintenanceVehicle.set(vehicle);
  }

  closeMaintenance(): void {
    this.maintenanceVehicle.set(null);
    this.loadVehicles();
  }

  delete(): void {
    const vehicle = this.vehicleToDelete();
    if (!vehicle) {
      return;
    }

    this.deleting.set(true);
    this.error.set('');
    this.api.deleteVehicle(vehicle.id)
      .pipe(finalize(() => this.deleting.set(false)))
      .subscribe({
        next: () => {
          this.vehicles.update((items) => items.filter((item) => item.id !== vehicle.id));
          this.vehicleToDelete.set(null);
        },
        error: (error: unknown) => this.error.set(this.getErrorMessage(error))
      });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 404) {
      return 'That vehicle could not be found.';
    }
    if (error instanceof HttpErrorResponse && error.status === 400) {
      return 'Please check the vehicle details and try again.';
    }
    return 'Unable to complete that request. Please try again.';
  }
}
