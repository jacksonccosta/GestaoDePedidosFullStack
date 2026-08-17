# Pedidos Web — Front-end (Angular 20)

SPA de gestão de pedidos que consome a API .NET. Faz parte do projeto principal — veja o [README na raiz](../../README.md) para a visão completa e instruções de execução com Docker.

## Desenvolvimento

```bash
npm install
npm start        # http://localhost:4200
```

A URL da API é configurada em `src/environments/environment.ts` (desenvolvimento) e
`src/environments/environment.production.ts` (produção, servida atrás do Nginx via `/api`).

## Build de produção

```bash
npm run build
```

## Organização

- `src/app/core` — modelos, serviços HTTP e o *interceptor* de erros.
- `src/app/features/pedidos` — tela de listagem (tabela, filtros e paginação) e formulário de criação/edição.
- `src/app/shared` — diálogos reutilizáveis (confirmação).
