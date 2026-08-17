export interface ItemPedido {
  id: number;
  idProduto: number;
  nomeProduto: string;
  valorUnitario: number;
  quantidade: number;
}

export interface Pedido {
  id: number;
  nomeCliente: string;
  emailCliente: string;
  pago: boolean;
  valorTotal: number;
  itensPedido: ItemPedido[];
}

export interface ItemPedidoRequest {
  idProduto: number;
  quantidade: number;
}

export interface PedidoRequest {
  nomeCliente: string;
  emailCliente: string;
  pago: boolean;
  itens: ItemPedidoRequest[];
}

export interface FiltroPedidos {
  nomeCliente?: string | null;
  pago?: boolean | null;
  pagina: number;
  tamanhoPagina: number;
}
