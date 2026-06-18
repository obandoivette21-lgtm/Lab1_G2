import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'pedidos',
    loadComponent: () => import('./pages/pedido-list/pedido-list.page').then((m) => m.PedidoListPage),
  },
  {
    path: 'pedidos/nuevo',
    loadComponent: () => import('./pages/pedido-form/pedido-form.page').then((m) => m.PedidoFormPage),
  },
  {
    path: 'pedidos/editar/:id',
    loadComponent: () => import('./pages/pedido-form/pedido-form.page').then((m) => m.PedidoFormPage),
  },
  {
    path: '',
    redirectTo: 'pedidos',
    pathMatch: 'full',
  },
];
