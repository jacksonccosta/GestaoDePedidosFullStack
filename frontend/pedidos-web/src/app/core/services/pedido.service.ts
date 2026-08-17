import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { FiltroPedidos, Pedido, PedidoRequest } from '../models/pedido.model';
import { Paginacao } from '../models/paginacao.model';

@Injectable({ providedIn: 'root' })
export class PedidoService {
  private readonly http = inject(HttpClient);
  private readonly recurso = `${environment.apiUrl}/pedidos`;

  listar(filtro: FiltroPedidos): Observable<Paginacao<Pedido>> {
    let params = new HttpParams()
      .set('pagina', filtro.pagina)
      .set('tamanhoPagina', filtro.tamanhoPagina);

    if (filtro.nomeCliente) {
      params = params.set('nomeCliente', filtro.nomeCliente);
    }

    if (filtro.pago !== null && filtro.pago !== undefined) {
      params = params.set('pago', filtro.pago);
    }

    return this.http.get<Paginacao<Pedido>>(this.recurso, { params });
  }

  obterPorId(id: number): Observable<Pedido> {
    return this.http.get<Pedido>(`${this.recurso}/${id}`);
  }

  criar(pedido: PedidoRequest): Observable<Pedido> {
    return this.http.post<Pedido>(this.recurso, pedido);
  }

  atualizar(id: number, pedido: PedidoRequest): Observable<Pedido> {
    return this.http.put<Pedido>(`${this.recurso}/${id}`, pedido);
  }

  remover(id: number): Observable<void> {
    return this.http.delete<void>(`${this.recurso}/${id}`);
  }
}
