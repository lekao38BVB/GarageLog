import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AccessTokenResponse,
  LoginRequest,
  MaintenanceRecord,
  MaintenanceRecordPayload,
  RegisterRequest,
  RegisterResponse,
  Vehicle,
  VehiclePayload
} from '../models/api-models';

@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly http = inject(HttpClient);

  getVehicles(): Observable<Vehicle[]> {
    return this.http.get<Vehicle[]>('/api/vehicles');
  }

  login(request: LoginRequest): Observable<AccessTokenResponse> {
    return this.http.post<AccessTokenResponse>('/api/identity/login', request);
  }

  register(request: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>('/api/identity/register', request);
  }

  getVehicle(id: string): Observable<Vehicle> {
    return this.http.get<Vehicle>(`/api/vehicles/${id}`);
  }

  createVehicle(payload: VehiclePayload): Observable<Vehicle> {
    return this.http.post<Vehicle>('/api/vehicles', payload);
  }

  updateVehicle(id: string, payload: VehiclePayload): Observable<Vehicle> {
    return this.http.put<Vehicle>(`/api/vehicles/${id}`, payload);
  }

  deleteVehicle(id: string): Observable<void> {
    return this.http.delete<void>(`/api/vehicles/${id}`);
  }

  getMaintenanceRecords(vehicleId: string): Observable<MaintenanceRecord[]> {
    return this.http.get<MaintenanceRecord[]>(
      `/api/vehicles/${vehicleId}/maintenance-records`
    );
  }

  createMaintenanceRecord(
    vehicleId: string,
    payload: MaintenanceRecordPayload
  ): Observable<MaintenanceRecord> {
    return this.http.post<MaintenanceRecord>(
      `/api/vehicles/${vehicleId}/maintenance-records`,
      payload
    );
  }
}
