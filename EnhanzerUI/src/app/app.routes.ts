import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { PurchaseBillComponent } from './components/purchase-bill/purchase-bill.component';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'purchase-bill', component: PurchaseBillComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/login' }
];
