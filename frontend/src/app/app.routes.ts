import { Routes } from '@angular/router';
import { ProductListComponent } from './catalog/product-list/product-list';
import { LoginComponent } from './auth/login/login';
import { RegisterComponent } from './auth/register/register';
import { OrderListComponent } from './orders/order-list/order-list';
import { OrderFormComponent } from './orders/order-form/order-form';

export const routes: Routes = [
  { path: '', redirectTo: '/products', pathMatch: 'full' },
  { path: 'products', component: ProductListComponent },
  { path: 'orders', component: OrderListComponent },
  { path: 'orders/new', component: OrderFormComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent }
];
