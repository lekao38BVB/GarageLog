import { Routes } from '@angular/router';
import { authGuard } from './auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'vehicles' },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login').then((module) => module.Login)
  },
  {
    path: 'signup',
    loadComponent: () => import('./pages/signup/signup').then((module) => module.Signup)
  },
  {
    path: 'vehicles',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/vehicles/vehicles').then((module) => module.Vehicles)
  },
  { path: '**', redirectTo: 'vehicles' }
];
