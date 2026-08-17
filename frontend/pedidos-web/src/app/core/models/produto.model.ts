export interface Produto {
  id: number;
  nomeProduto: string;
  valor: number;
}

export interface ProdutoRequest {
  nomeProduto: string;
  valor: number;
}
