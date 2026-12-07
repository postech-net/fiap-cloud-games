# Linguagem ubíqua — FIAP Cloud Games

## Biblioteca de jogos adquiridos

No MVP da Fase 1, a biblioteca de um usuário é representada pelo conjunto de registros de `Purchase` associados ao usuário autenticado.

- **Purchase** representa a aquisição de um jogo.
- **Game** representa o jogo disponível na plataforma.
- **GameLibrary** é o conceito de negócio para a coleção de jogos adquiridos por um usuário; não é uma entidade persistida separadamente nesta fase.
- `PurchaseService.GetMyPurchasesAsync` é o caso de uso que consulta a biblioteca do usuário.
- O endpoint `GET /api/purchases/my` retorna os jogos adquiridos pelo usuário autenticado.

Essa decisão evita duplicar dados: a biblioteca é derivada das compras existentes. Em uma fase futura, `GameLibrary` poderá ganhar uma abstração própria caso sejam necessários favoritos, categorias, progresso, compartilhamento ou outras operações que não pertençam a `Purchase`.

## Glossário do domínio

| Termo | Significado |
|---|---|
| `User` | Pessoa cadastrada e autenticada na plataforma. |
| `Game` | Jogo digital disponível para compra. |
| `Promotion` | Oferta temporária com preço inferior ao preço original do jogo. |
| `Purchase` | Registro da aquisição de um jogo por um usuário. |
| `GameLibrary` | Coleção conceitual de jogos adquiridos por um usuário, derivada de suas compras. |
| `UserRoles.User` | Usuário que acessa a plataforma e sua biblioteca. |
| `UserRoles.Admin` | Administrador que gerencia jogos, usuários e promoções. |
| `ExternalId` | Identificador público exposto pela API. |
| `Id` | Identificador interno persistido no banco de dados. |

## Regra de nomenclatura

O código usa os termos de domínio em inglês para manter consistência entre entidades, serviços, repositórios e contratos. As mensagens retornadas ao consumidor da API permanecem em português. Roles devem ser referenciadas por `nameof(UserRoles.User)` e `nameof(UserRoles.Admin)`, evitando literais espalhados pelos controllers.
