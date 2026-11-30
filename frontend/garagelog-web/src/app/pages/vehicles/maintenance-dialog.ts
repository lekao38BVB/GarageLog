import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, Input, Output, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import {
  MaintenanceCategory,
  MaintenanceRecord,
  MaintenanceRecordPayload
} from '../../models/api-models';
import { ApiClient } from '../../services/api-client';

@Component({
  selector: 'app-maintenance-dialog',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './maintenance-dialog.html',
  styleUrl: './maintenance-dialog.scss'
})
export class MaintenanceDialog {
  private readonly api = inject(ApiClient);
  private readonly formBuilder = inject(FormBuilder);

  @Input({ required: true }) vehicleId = '';
  @Output() readonly closed = new EventEmitter<void>();

  readonly records = signal<MaintenanceRecord[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly formOpen = signal(false);

  readonly categories = [
    { value: MaintenanceCategory.General, label: 'General' },
    { value: MaintenanceCategory.Engine, label: 'Engine' },
    { value: MaintenanceCategory.Brakes, label: 'Brakes' },
    { value: MaintenanceCategory.Tires, label: 'Tires' },
    { value: MaintenanceCategory.Electrical, label: 'Electrical' },
    { value: MaintenanceCategory.Fluids, label: 'Fluids' }
  ];

  readonly form = this.formBuilder.nonNullable.group({
    description: ['', [Validators.required, Validators.maxLength(500)]],
    category: [MaintenanceCategory.General, [Validators.required]],
    cost: [0, [Validators.required, Validators.min(0)]],
    mileage: [0, [Validators.required, Validators.min(0)]],
    serviceDate: [this.getToday(), [Validators.required]]
  });

  ngOnInit(): void {
    this.loadRecords();
  }

  loadRecords(): void {
    this.loading.set(true);
    this.error.set('');
    this.api.getMaintenanceRecords(this.vehicleId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (records) => this.records.set(records),
        error: (error: unknown) => this.error.set(this.getErrorMessage(error))
      });
  }

  openForm(): void {
    this.form.reset({
      description: '',
      category: MaintenanceCategory.General,
      cost: 0,
      mileage: 0,
      serviceDate: this.getToday()
    });
    this.error.set('');
    this.formOpen.set(true);
  }

  closeForm(): void {
    if (!this.saving()) {
      this.formOpen.set(false);
    }
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload: MaintenanceRecordPayload = this.form.getRawValue();
    this.saving.set(true);
    this.error.set('');

    this.api.createMaintenanceRecord(this.vehicleId, payload)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: (record) => {
          this.records.update((records) => [...records, record]);
          this.formOpen.set(false);
        },
        error: (error: unknown) => this.error.set(this.getErrorMessage(error))
      });
  }

  categoryLabel(category: MaintenanceCategory): string {
    return this.categories.find((item) => item.value === category)?.label ?? 'Unknown';
  }

  close(): void {
    this.closed.emit();
  }

  private getToday(): string {
    return new Date().toISOString().slice(0, 10);
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 404) {
      return 'Maintenance records are unavailable for this vehicle.';
    }
    if (error instanceof HttpErrorResponse && error.status === 400) {
      return 'Please check the maintenance details and try again.';
    }
    return 'Unable to load or save maintenance records. Please try again.';
  }
}
