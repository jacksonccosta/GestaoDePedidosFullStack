# Gestão de Pedidos — Full Stack .NET + Angular

Aplicação full stack para o CRUD de **Pedidos**, desenvolvida como resposta ao desafio técnico.
O back-end é uma API REST em **.NET 9** seguindo **Clean Architecture**, **DDD** e **SOLID**; o front-end é uma SPA em **Angular 20** com **Angular Material**.

---

## Sumário

- [Arquitetura](#arquitetura)
- [Decisões de projeto](#decisões-de-projeto)
- [Stack](#stack)
- [Como executar](#como-executar)
  - [Opção 1 — Docker Compose (tudo pronto)](#opção-1--docker-compose-tudo-pronto)
  - [Opção 2 — Execução local](#opção-2--execução-local)
- [Banco de dados e migrations](#banco-de-dados-e-migrations)
- [API](#api)
- [Testes](#testes)
- [Estrutura de pastas](#estrutura-de-pastas)

---

## Arquitetura

O back-end segue **Clean Architecture**, com dependências sempre apontando para o centro (o domínio):

```
┌───────────────────────────────────────────────┐
│                 Pedidos.Api                    │  Controllers, Middleware, Swagger, DI
│   ┌───────────────────────────────────────┐   │
│   │            Pedidos.Application         │   │  Services, DTOs, Validators, Mapping
│   │   ┌───────────────────────────────┐   │   │
│   │   │         Pedidos.Domain        │   │   │  Entidades, VOs, regras, contratos
│   │   └───────────────────────────────┘   │   │
│   └───────────────────────────────────────┘   │
│              Pedidos.Infrastructure            │  EF Core, Repositórios, UoW, Migrations
└───────────────────────────────────────────────┘
```

- **Domain** — coração da aplicação, sem dependências externas. Contém o agregado `Pedido`, as entidades `ItemPedido` e `Produto`, o *value object* `Email`, exceções de domínio e as **interfaces** de repositório/unit of work.
- **Application** — orquestra os casos de uso através de *services*, expõe **DTOs**, valida a entrada com **FluentValidation** e mapeia entidades para as respostas.
- **Infrastructure** — implementa a persistência com **EF Core** (repositórios, unit of work, configurações *Fluent API*, migrations e seed).
- **Api** — camada de apresentação: controllers REST, *middleware* de tratamento de erros, **Swagger** e composição da injeção de dependências.

## Decisões de projeto

- **Agregado rico e encapsulado** — `Pedido` é a raiz do agregado e controla seus itens. A coleção é exposta como somente-leitura (`IReadOnlyCollection`) e só é alterada por métodos de negócio (`AdicionarItem`, `AtualizarDadosCliente`, `DefinirPagamento`). Não há *setters* públicos, garantindo que o objeto nunca entre em estado inválido.
- **Preço "congelado" no item (snapshot)** — a tabela `ItensPedido` fornecida não possui coluna de preço. Como o `valorUnitario` precisa refletir o valor **praticado naquele pedido**, foi adicionada a coluna `ValorUnitario` em `ItensPedido`, preenchida no momento da inclusão do item. Assim, alterações posteriores no preço do produto **não** afetam pedidos já realizados. O `valorTotal` do pedido e o subtotal de cada item são **calculados** a partir desse valor.
- **`Email` como Value Object** — encapsula a validação e a normalização do e-mail, persistido via *value converter* do EF Core.
- **Tratamento de erros padronizado (RFC 7807)** — um *middleware* global converte exceções em `ProblemDetails`/`ValidationProblemDetails`:
  - `400 Bad Request` — payload inválido (FluentValidation) ou produto inexistente na criação;
  - `404 Not Found` — pedido inexistente;
  - `422 Unprocessable Entity` — violação de regra de negócio do domínio;
  - `500 Internal Server Error` — erros não previstos (mensagem detalhada apenas em *Development*).
- **Paginação e filtros** — a listagem de pedidos aceita `pagina`, `tamanhoPagina`, `nomeCliente` e `pago`, retornando um envelope com total de registros e de páginas.
- **Provider de banco flexível** — a aplicação roda com **SQL Server** (migrations) ou **EF Core InMemory**, selecionável por configuração. O padrão local é InMemory, para executar sem nenhuma dependência externa; o Docker Compose usa SQL Server.

### Padrões de projeto aplicados

Repository · Unit of Work · Value Object · Aggregate Root · Factory Method · DTO · Options · Dependency Injection · Middleware · Result via exceções de domínio mapeadas para HTTP.

## Stack

| Camada     | Tecnologias |
|------------|-------------|
| Back-end   | .NET 9, ASP.NET Core Web API, EF Core 9, FluentValidation, Swashbuckle (Swagger) |
| Testes     | xUnit, Moq, Shouldly |
| Front-end  | Angular 20 (standalone + signals), Angular Material, RxJS, SCSS |
| Infra      | Docker, Docker Compose, SQL Server 2022, Nginx, GitHub Actions |

## Como executar

### Opção 1 — Docker Compose (tudo pronto)

Sobe banco (SQL Server), API e front-end de uma vez:

```bash
docker compose up --build
```

- Front-end: <http://localhost:4200>
- Swagger da API: <http://localhost:5080/swagger>

As **migrations** são aplicadas automaticamente na inicialização da API e alguns produtos são inseridos como carga inicial.

### Opção 2 — Execução local

Pré-requisitos: **.NET SDK 9**, **Node 22+** e **Angular CLI**.

**Back-end** (usa InMemory por padrão, não requer banco):

```bash
cd backend
dotnet run --project src/Pedidos.Api
```

A API sobe em <http://localhost:5080> e o Swagger abre automaticamente.

**Front-end**:

```bash
cd frontend/pedidos-web
npm install
npm start
```

O app fica disponível em <http://localhost:4200> e consome a API em `http://localhost:5080/api`.

## Banco de dados e migrations

O modelo relacional reflete a modelagem do desafio, com a adição da coluna de preço no item:

- **Pedido** (`Id`, `NomeCliente` varchar(60), `EmailCliente` varchar(60), `DataCriacao` datetime, `Pago` bit)
- **ItensPedido** (`Id`, `IdPedido` FK, `IdProduto` FK, `Quantidade` int, `ValorUnitario` decimal(10,2))
- **Produto** (`Id`, `NomeProduto` varchar(20), `Valor` decimal(10,2))

Há um índice único em `ItensPedido(IdPedido, IdProduto)`: um produto aparece uma única vez por pedido (novas quantidades são agrupadas).

Para trabalhar com as migrations manualmente (SQL Server):

```bash
cd backend
# aplicar as migrations em um banco configurado
dotnet ef database update --project src/Pedidos.Infrastructure --startup-project src/Pedidos.Api

# criar uma nova migration
dotnet ef migrations add NomeDaMigration --project src/Pedidos.Infrastructure --startup-project src/Pedidos.Api --output-dir Persistence/Migrations
```

Para rodar localmente **com SQL Server** em vez de InMemory, ajuste `backend/src/Pedidos.Api/appsettings.json`:

```json
"Database": { "Provider": "SqlServer" },
"ConnectionStrings": { "DefaultConnection": "Server=localhost,1433;Database=PedidosDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;" }
```

## API

Documentação interativa via **Swagger** em `/swagger`.

| Método   | Rota                    | Descrição                                    | Status |
|----------|-------------------------|----------------------------------------------|--------|
| `GET`    | `/api/pedidos`          | Lista pedidos (paginação + filtros)          | 200 |
| `GET`    | `/api/pedidos/{id}`     | Detalha um pedido (**modelo JSON 1**)        | 200 / 404 |
| `POST`   | `/api/pedidos`          | Cria um pedido                               | 201 / 400 |
| `PUT`    | `/api/pedidos/{id}`     | Atualiza um pedido                           | 200 / 400 / 404 |
| `DELETE` | `/api/pedidos/{id}`     | Remove um pedido                             | 204 / 404 |
| `GET`    | `/api/produtos`         | Lista produtos                               | 200 |
| `POST`   | `/api/produtos`         | Cria um produto                              | 201 / 400 |

**Resposta do GET de Pedido (JSON 1):**

```json
{
  "id": 1,
  "nomeCliente": "Ana Souza",
  "emailCliente": "ana@teste.com",
  "pago": false,
  "valorTotal": 9329.70,
  "itensPedido": [
    {
      "id": 1,
      "idProduto": 1,
      "nomeProduto": "Notebook",
      "valorUnitario": 4599.90,
      "quantidade": 2
    }
  ]
}
```

O arquivo [`backend/src/Pedidos.Api/Pedidos.Api.http`](backend/src/Pedidos.Api/Pedidos.Api.http) traz exemplos prontos de todas as requisições (incluindo casos de erro).

## Testes

Cobrem o domínio, a **camada de serviço** e a **camada de visualização (controller)** — incluindo o `GET` (obrigatório) e o `POST` de pedidos.

```bash
cd backend
dotnet test
```

Destaques:
- `PedidoServiceTests` — listagem/paginação, obtenção por id (sucesso e 404), criação, validação de payload e de produto inexistente.
- `PedidosControllerTests` — respostas HTTP corretas (`200`, `201 CreatedAtRoute`, `204`) e propagação de erros.
- `PedidoTests` — regras do agregado: cálculo do `valorTotal`, congelamento do preço unitário e invariantes.

## Estrutura de pastas

```
desafio/
├── backend/
│   ├── src/
│   │   ├── Pedidos.Domain/          # Entidades, VOs, exceções e contratos
│   │   ├── Pedidos.Application/     # Services, DTOs, validators, mapping
│   │   ├── Pedidos.Infrastructure/  # EF Core, repositórios, UoW, migrations
│   │   └── Pedidos.Api/             # Controllers, middleware, Swagger
│   ├── tests/
│   │   └── Pedidos.UnitTests/       # xUnit + Moq + Shouldly
│   └── Dockerfile
├── frontend/
│   └── pedidos-web/                 # Angular 20 + Material
│       ├── src/app/core/            # Models, services, interceptor
│       ├── src/app/features/        # Telas de pedidos (lista e formulário)
│       ├── src/app/shared/          # Componentes reutilizáveis
│       ├── Dockerfile
│       └── nginx.conf
├── docker-compose.yml
└── README.md
```
