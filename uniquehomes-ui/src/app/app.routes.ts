import { Routes } from '@angular/router';
import { LoginComponent } from './features/authentication/login/login';
import { Dashboard } from './features/dashboard/dashboard';
import { UserComponent } from './features/users/users';
import {  authGuard } from './core/interceptors/auth.guard'


export const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  { path: 'users', component: UserComponent, canActivate: [authGuard] },
  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  }
];
