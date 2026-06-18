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
    path: 'clientes',
    loadComponent: () => import('./pages/cliente-list/cliente-list.page').then((m) => m.ClienteListPage),
  },
  {
    path: 'clientes/nuevo',
    loadComponent: () => import('./pages/cliente-form/cliente-form.page').then((m) => m.ClienteFormPage),
  },
  {
    path: 'clientes/editar/:id',
    loadComponent: () => import('./pages/cliente-form/cliente-form.page').then((m) => m.ClienteFormPage),
  },
  {
    path: 'productos',
    loadComponent: () => import('./pages/producto-list/producto-list.page').then((m) => m.ProductoListPage),
  },
  {
    path: 'productos/nuevo',
    loadComponent: () => import('./pages/producto-form/producto-form.page').then((m) => m.ProductoFormPage),
  },
  {
    path: 'productos/editar/:id',
    loadComponent: () => import('./pages/producto-form/producto-form.page').then((m) => m.ProductoFormPage),
  },
  {
    path: '',
    redirectTo: 'pedidos',
    pathMatch: 'full',
  },
];
