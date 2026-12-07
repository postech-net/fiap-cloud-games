# Relatório de Auditoria — FIAP Cloud Games

**Escopo:** análise estática da solução `FiapCloudGames` contra o Tech Challenge da Fase 1.

**Data da análise:** 2026-02-13

**Target atual identificado:** .NET 10 (`net10.0`) em todos os projetos.

**Resultado da compilação:** aprovado.

## 1. Resumo executivo

A solução já possui uma base funcional para o MVP: monólito organizado em projetos de Domínio, Aplicação, Infraestrutura e Web API; persistência com Entity Framework Core/PostgreSQL e migrations; autenticação JWT; autorização por papel; endpoints para usuários, jogos, promoções e compras; validators para vários requests; middleware de exceções e logging.

O projeto ainda não está pronto para ser apresentado como totalmente aderente ao Tech Challenge. As maiores pendências são a ausência de testes automatizados, a ausência de documentação DDD/Event Storming e README de entrega, validações incompletas de usuário, inconsistência na política de erros e uma linguagem ubíqua/nomenclatura que mistura padrões em português e inglês e diferentes convenções de DTO/identificadores.

### Classificação geral

- **Base técnica:** boa, com build aprovado.
- **Aderência funcional:** parcial; o fluxo principal está presente, mas há gaps de validação e padronização.
- **Qualidade exigida pelo desafio:** insuficiente enquanto testes e evidências de TDD/BDD não forem adicionados.
- **DDD:** parcial; há entidades e algumas invariantes, mas as regras de promoção/compra estão concentradas em Application e a documentação de Event Storming não foi encontrada.
- **Consistência de linguagem:** precisa de uma rodada de padronização antes da entrega.

## 2. Matriz de requisitos do Tech Challenge

| Requisito | Situação | Evidência / pendência |
|---|---|---|
| Cadastro de usuário com nome, e-mail e senha | Parcialmente atendido | `Application/DTOs/UserRequestDto.cs` possui os campos e também `BirthDate`. O validator valida e-mail e senha, mas não valida explicitamente nome e data de nascimento. |
| Validação de e-mail | Atendido | `Application/Validators/UserRequestValidator.cs` usa `EmailAddress.IsValid`. |
| Senha segura | Atendido | `UserRequestValidator` usa `PasswordPolicy.Validate`; confirmar testes das regras. |
| Autenticação JWT | Atendido | `Program.cs` configura `JwtBearer`; `JwtTokenService` existe na Infraestrutura. |
| Usuário e administrador | Parcialmente atendido | Controllers usam roles, mas há strings literais (`"User"`, `"Admin"`) em vez de `nameof(UserRoles.User/Admin)` em alguns pontos. |
| Administrador cadastra jogos | Atendido | `GamesController` possui POST protegido por role Admin. |
| Administrador administra usuários | Atendido | `AdminUsersController` possui consulta, bloqueio, desbloqueio e alteração de role. |
| Administrador cria promoções | Atendido | `PromotionsController` possui POST/PUT/DELETE protegido por Admin. |
| Biblioteca de jogos adquiridos | Parcialmente atendido | `PurchaseService.GetMyPurchasesAsync` lista compras do usuário; não há uma abstração denominada `Library`/`GameLibrary`, embora o comportamento exista. |
| Monólito | Atendido | Um Web API com camadas Application, Domain e Infrastructure. |
| EF Core | Atendido | `AppDbContext`, configurações e repositórios na Infraestrutura. |
| Migrations | Atendido | Existem migrations em `FiapCloudGames.Infrastructure/Data/Migrations`. |
| Middleware de erros | Parcialmente atendido | Existe `ExceptionHandlingMiddleware`, porém o projeto mistura exceptions próprias, `UnauthorizedAccessException`, `Result` e conversões manuais nos controllers. |
| Logs estruturados | Atendido | `RequestLoggingMiddleware` e logs com templates estruturados nos serviços. |
| Swagger | Parcialmente atendido | Swagger está configurado em `Program.cs`, mas o título é `Gestão Financeira API` e a descrição fala de despesas/receitas, evidência de cópia de outro domínio. |
| Testes unitários | Pendente | Não foi encontrado projeto, arquivo ou diretório de testes. |
| TDD/BDD em ao menos um módulo | Pendente | Não há evidência de testes que demonstre TDD/BDD. |
| Event Storming de criação de jogos e usuários | Pendente | Não foi encontrada documentação correspondente na pasta `Documentacao`. |
| README completo | Pendente | Não foi encontrado `README.md` no repositório. |
| Entrega PDF/TXT | Pendente antes deste relatório | Este relatório passa a fornecer uma evidência técnica, mas ainda faltam dados do grupo, participantes, links da documentação, repositório e vídeo. |
| .NET 8 solicitado no enunciado | Divergente | Todos os projetos usam `net10.0`. É uma decisão válida apenas se o curso aceitar a atualização; caso contrário, deve-se alinhar para .NET 8. |

### Itens opcionais não avaliados como bloqueadores

MongoDB, Dapper e GraphQL são opcionais no enunciado. A ausência deles não deve ser tratada como pendência obrigatória.

## 3. Arquitetura e DDD

### Pontos positivos

- Separação clara entre `Domain`, `Application`, `FiapCloudGames.Infrastructure` e `FiapCloudGames.WebApi`.
- Entidades `User` e `Game` possuem métodos de criação/atualização e protegem parte de suas invariantes.
- Value Object `EmailAddress` e regra de domínio `PasswordPolicy` são boas escolhas para representar conceitos do domínio.
- Repositórios são abstraídos por interfaces e implementados na Infraestrutura.
- Migrations, configurações EF Core e interceptor de auditoria estão isolados na Infraestrutura.

### Pontos que reduzem a aderência a Clean Architecture

1. `Application/Interfaces/IDbRepository.cs` está fisicamente na Application, mas declara o namespace `FiapCloudGames.Infrastructure.Data.Interfaces`. Os serviços da Application precisam importar um namespace da Infraestrutura. O contrato deve pertencer semanticamente à Application, por exemplo `FiapCloudGames.Application.Interfaces`, e a implementação deve permanecer na Infraestrutura.
2. Regras relevantes de promoção e compra estão no `PromotionService` e `PurchaseService`, enquanto `Promotion` e `Purchase` são entidades predominantemente anêmicas, com setters públicos. Para DDD mais consistente, invariantes como preço promocional, período e criação da compra devem ser protegidas por métodos/fábricas no domínio.
3. `GameService` captura `Exception` genérica e cria `BusinessException` com `ex.Message`. Isso mistura falha técnica com regra de negócio e pode expor detalhes internos. Deve capturar apenas exceções esperadas ou deixar o middleware tratar falhas inesperadas.
4. Os controllers alternam entre retornar `Result`, converter códigos manualmente e lançar `BusinessException` diretamente. A política de erro deve ser centralizada.
5. A documentação de Event Storming não está versionada no repositório. Para a entrega, devem existir pelo menos os fluxos de criação de usuário e criação de jogo, com comandos, eventos, regras e atores.

## 4. Linguagem ubíqua

### Termos coerentes já presentes

- `User`, `Game`, `Promotion` e `Purchase` aparecem como entidades, serviços, repositórios e respostas.
- `ExternalId` representa o identificador público e `Id` o identificador interno nas entidades.
- `CreatedAt`, `PurchasedAt`, `StartDate` e `EndDate` comunicam conceitos de tempo de forma compreensível.

### Misturas que precisam ser resolvidas

- O domínio usa nomes em inglês (`Game`, `Promotion`, `Purchase`, `ExternalId`), mas mensagens, logs e alguns conceitos de API estão em português. Isso não é necessariamente errado, porém deve ser uma decisão explícita: código e contratos em inglês, mensagens para o consumidor em português, ou tudo em português. O estado atual não é uniforme.
- `GameService` usa mensagens como `Criação de Game falhou`, enquanto o termo de domínio é `Game` e os demais serviços usam `jogo` nas mensagens. Escolher `Game` ou `Jogo` e aplicar de forma consistente.
- O caso de uso de compra é chamado `PurchaseAsync`, enquanto criação e atualização nos demais serviços usam `CreateAsync` e `UpdateAsync`. Recomenda-se `CreateAsync` para manter o padrão de comandos, ou `PurchaseGameAsync` se a intenção for nomear explicitamente o comportamento de negócio.
- A resposta de compra expõe `OriginalPrice`, enquanto a promoção e a entidade usam `OldPrice`. Deve existir um único termo de negócio, preferencialmente `OriginalPrice` se esse for o significado exposto ao cliente.
- A biblioteca do usuário aparece como compras (`Purchase`) e não como um conceito explícito de domínio (`GameLibrary`). Para a Fase 1 isso pode funcionar, mas vale documentar que a biblioteca é a coleção de jogos adquiridos, evitando ambiguidade futura.

## 5. Padronização de DTOs, requests e responses

### Inconsistências encontradas

1. **Sufixo `DTO` versus `Dto`**
   - `CreateGameRequestDTO` e `UpdateGameRequestDTO` usam `DTO`.
   - `CreatePromotionRequestDto`, `UpdatePromotionRequestDto`, `CreatePurchaseRequestDto` e `UserRequestDto` usam `Dto`.
   - Recomendação: adotar `Dto` em todos os tipos, por exemplo `CreateGameRequestDto`.

2. **Ordem dos termos no nome**
   - `UserRequestDto` e `UserUpdateRequest` representam requests, mas usam ordens diferentes.
   - `LoginRequest` e `ChangeUserRoleRequest` não possuem o sufixo `Dto`.
   - Recomendação: usar uma convenção única: `CreateUserRequest`, `UpdateUserRequest`, `LoginRequest`, `ChangeUserRoleRequest`, e reservar `Response` para saídas. Se o time optar por marcar DTO explicitamente, aplicar `Dto` em todos.

3. **Records e estilo de declaração**
   - Alguns records são `sealed`, outros não.
   - `CreateGameRequestDTO` possui corpo vazio desnecessário.
   - `LoginRequest` usa namespace com bloco, enquanto os demais usam file-scoped namespace.
   - Recomendação: records de transporte `public sealed record`, file-scoped namespace e sem corpo vazio.

4. **Identificadores públicos**
   - Controllers alternam `id`, `uuid` e `externalId` para o mesmo conceito.
   - Requests usam `GameId` como `Guid`, enquanto entidades/repositórios usam `GameId` como `long` interno e `ExternalId` como `Guid` público.
   - Recomendação: requests e rotas públicas devem usar `GameExternalId`/`PromotionExternalId`, ou uma convenção de API consistente (`externalId`). Não usar `GameId` para um GUID quando o domínio reserva `Id` para o valor interno.

5. **Tipos de data**
   - Respostas misturam `DateTime`, `DateTimeOffset` e entidades com ambos.
   - Recomendação: padronizar instantes de API em `DateTimeOffset` e datas civis em `DateOnly`; documentar conversão UTC.

6. **Rotas e parâmetros**
   - `GamesController` usa `uuid` e possui o método `GerUserByExternalId`, com typo e nome de usuário em um controller de jogos.
   - Promotions usa `id`, users usa `externalId` e games usa `uuid`.
   - Recomendação: usar `externalId` em todos os controllers e corrigir nomes de métodos para o recurso correto.

## 6. Exceptions, Result e tratamento de erros

### Situação atual

- Existem `BusinessException`, `ConflictException`, `NotFoundException` e `UnauthorizedException` no domínio.
- O middleware reconhece `BusinessException`, `ConflictException`, `NotFoundException` e `UnauthorizedAccessException`.
- `UnauthorizedException` existe, mas `PurchaseService` lança `UnauthorizedAccessException`. Há duas representações para o mesmo conceito.
- `NotFoundException` retorna mensagem em inglês (`was not found`), enquanto a maioria das mensagens está em português.
- `BusinessException` e `NotFoundException` não são `sealed`, enquanto outras exceptions são; o padrão de declaração é inconsistente.
- `Result<T>` existe, mas vários serviços lançam exceptions e outros retornam `Result.Failure`. Controllers precisam conhecer códigos como `duplicate_email` e `not_found` e, em compras, transformam um resultado em exception.
- `GameService` captura qualquer `Exception`, embrulha a mensagem e usa o termo `Game` em português misturado.

### Padrão recomendado

Adotar uma única estratégia para o MVP:

1. Serviços retornam `Result<T>` para erros de negócio esperados, ou lançam exceptions de domínio de forma consistente; não misturar os dois no mesmo fluxo.
2. O middleware converte exceptions conhecidas em `ProblemDetails` ou em um envelope de erro único.
3. Usar apenas `UnauthorizedException` do domínio, ou apenas `UnauthorizedAccessException`; para a arquitetura atual, recomenda-se a exception própria com mapeamento centralizado.
4. Padronizar códigos: `validation_error`, `not_found`, `conflict`, `unauthorized`, `business_rule`.
5. Não retornar `ex.Message` de exceções genéricas ao cliente.
6. Usar mensagens de API em um idioma único e estável; recomenda-se português neste projeto acadêmico, com nomes de código em inglês.

## 7. Pendências priorizadas

### P0 — Bloqueadoras da entrega

1. Criar projeto de testes unitários e cobrir `PasswordPolicy`, `EmailAddress`, validators, criação/atualização de `Game`, regras de promoção e compra duplicada.
2. Demonstrar TDD/BDD em pelo menos um módulo, preferencialmente validators ou criação de usuário.
3. Criar e versionar README com objetivo, arquitetura, requisitos, configuração do banco, migrations, execução, autenticação, usuários de demonstração e endpoints.
4. Versionar documentação DDD/Event Storming para criação de usuário e jogo.
5. Corrigir o Swagger para apresentar FCG, jogos, usuários, promoções e compras, removendo o texto de Gestão Financeira.

### P1 — Qualidade e consistência funcional

1. Completar `UserRequestValidator` com nome e data de nascimento e revisar o fluxo de atualização.
2. Unificar o tratamento de erros entre Result, controllers e middleware.
3. Unificar `UnauthorizedException`/`UnauthorizedAccessException` e mensagens de `NotFoundException`.
4. Corrigir `IDbRepository` para permanecer semanticamente na Application e remover a dependência nominal da Application em Infrastructure.
5. Corrigir inconsistências de identificadores (`id`, `uuid`, `externalId`, `GameId` GUID versus long).
6. Padronizar DTOs (`Dto` ou nenhum sufixo, mas não ambos), records, namespaces e nomes de requests.
7. Avaliar encapsulamento de `Promotion` e `Purchase` para mover invariantes ao domínio.

### P2 — Organização e apresentação

1. Padronizar `DateTimeOffset` nas respostas de instantes.
2. Renomear `OriginalPrice`/`OldPrice` conforme o termo escolhido no glossário.
3. Renomear `PurchaseAsync` ou documentar explicitamente que ele é o caso de uso de aquisição.
4. Remover arquivos temporários como `FiapCloudGames.Infrastructure.csproj.Backup.tmp`.
5. Adicionar health check, exemplos de requests e coleção HTTP/Postman como apoio à demonstração.
6. Confirmar se o curso aceita .NET 10; caso não aceite, alinhar os projetos para .NET 8.

## 8. Convenção ubíqua sugerida

| Conceito | Termo recomendado |
|---|---|
| Usuário | `User` |
| Jogo | `Game` |
| Promoção | `Promotion` |
| Compra/aquisição | `Purchase` |
| Biblioteca de jogos adquiridos | `GameLibrary` na documentação; implementação pode continuar baseada em `Purchase` no MVP |
| Identificador interno | `Id` (`long`) |
| Identificador público | `ExternalId` (`Guid`) |
| Request de criação | `Create{Entity}Request` |
| Request de atualização | `Update{Entity}Request` |
| Resposta | `{Entity}Response` ou `{Entity}ResponseDto`, aplicado uniformemente |
| Data/hora instantânea | `DateTimeOffset` |
| Data sem horário | `DateOnly` |
| Erro de validação | `validation_error` |
| Recurso inexistente | `not_found` |
| Conflito | `conflict` |
| Não autenticado | `unauthorized` |

## 9. Conclusão

O projeto possui uma base adequada para evoluir e já atende boa parte da infraestrutura obrigatória, mas ainda apresenta sinais de desenvolvimento incremental por pessoas/etapas diferentes: nomes de DTOs divergentes, identificadores públicos inconsistentes, exceções duplicadas, mistura de `Result` com exceptions, texto de Swagger de outro sistema e ausência das evidências acadêmicas de qualidade e DDD.

A sequência recomendada é concluir primeiro testes, README, Event Storming e Swagger; depois fazer uma rodada curta de padronização de contratos e erros. Essas ações aumentam a nota potencial e fazem o projeto parecer uma solução única, com linguagem ubíqua e decisões arquiteturais coerentes.

**Observação:** este relatório é uma auditoria estática. As conclusões sobre comportamento devem ser complementadas pelos testes automatizados e pela execução demonstrada no vídeo da entrega.
