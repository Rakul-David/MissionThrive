import { Routes } from '@angular/router';

import { authGuard } from './admin/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'register',
    loadComponent: () =>
      import('./register/register.component').then((m) => m.RegisterComponent)
  },
  {
    path: 'admin/login',
    loadComponent: () =>
      import('./admin/login/admin-login.component').then((m) => m.AdminLoginComponent)
  },
  {
    path: 'admin',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./admin/layout/admin-layout.component').then((m) => m.AdminLayoutComponent),
    children: [
      { path: '', redirectTo: 'registrations', pathMatch: 'full' },
      {
        path: 'registrations',
        loadComponent: () =>
          import('./admin/registrations/registrations-list.component').then((m) => m.RegistrationsListComponent)
      },
      {
        // 'new' must be declared before ':id' so it isn't captured as an id.
        path: 'registrations/new',
        loadComponent: () =>
          import('./admin/registrations/add-registration.component').then((m) => m.AddRegistrationComponent)
      },
      {
        path: 'registrations/:id',
        loadComponent: () =>
          import('./admin/registrations/registration-detail.component').then((m) => m.RegistrationDetailComponent)
      }
    ]
  },
  { path: '', redirectTo: 'register', pathMatch: 'full' },
  { path: '**', redirectTo: 'register' }
];
