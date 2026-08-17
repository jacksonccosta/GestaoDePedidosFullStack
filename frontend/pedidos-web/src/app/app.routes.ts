import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'pedidos',
    loadComponent: () =>
      import('./features/pedidos/pedido-lista/pedido-lista').then((m) => m.PedidoLista),
  },
  {
    path: 'pedidos/novo',
    loadComponent: () =>
      import('./features/pedidos/pedido-form/pedido-form').then((m) => m.PedidoForm),
  },
  {
    path: 'pedidos/:id/editar',
    loadComponent: () =>
      import('./features/pedidos/pedido-form/pedido-form').then((m) => m.PedidoForm),
  },
  { path: '', pathMatch: 'full', redirectTo: 'pedidos' },
  { path: '**', redirectTo: 'pedidos' },
];
