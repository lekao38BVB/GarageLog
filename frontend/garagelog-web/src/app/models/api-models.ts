export interface Vehicle {
  id: string;
  ownerId: string;
  make: string;
  model: string;
  year: number;
  currentMileage: number;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
}

export interface RegisterResponse {
  email: string;
  message: string;
}

export interface AccessTokenResponse {
  accessToken: string;
  expiresAt: string;
}

export interface VehiclePayload {
  make: string;
  model: string;
  year: number;
  currentMileage: number;
}

export enum MaintenanceCategory {
  General = 0,
  Engine = 1,
  Brakes = 2,
  Tires = 3,
  Electrical = 4,
  Fluids = 5
}

export interface MaintenanceRecord {
  id: string;
  vehicleId: string;
  description: string;
  category: MaintenanceCategory;
  cost: number;
  mileage: number;
  serviceDate: string;
}

export interface MaintenanceRecordPayload {
  description: string;
  category: MaintenanceCategory;
  cost: number;
  mileage: number;
  serviceDate: string;
}

export interface ApiProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}
