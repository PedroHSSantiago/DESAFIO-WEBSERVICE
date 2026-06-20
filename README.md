# Energy Monitor API — Desafio WebService ASP.NET Core 8

Projeto desenvolvido para a atividade **"DESAFIO: WEBSERVICE COM ASP.NET CORE 8"** (Fase 4 — Frameworks .NET).

## Tema ESG escolhido

**1 — Eficiência energética e sustentabilidade**

A API permite:
- Cadastrar e gerenciar **equipamentos** monitorados (com limite de consumo configurado).
- Registrar **leituras de consumo** enviadas por sensores (IoT simulado).
- Gerar **alertas automáticos** quando uma leitura ultrapassa o limite configurado.
- **Desativar automaticamente** um equipamento quando o consumo registrado é muito superior
  ao limite (simulando o desligamento automático via sensores IoT de equipamentos ociosos/com falha).
- Gerar **relatórios agregados** de consumo (total e por equipamento), com otimização via
  agregação no banco de dados (`GROUP BY`).

## Arquitetura

O projeto segue uma arquitetura em camadas com separação clara de responsabilidades
(análoga ao princípio de separação Model/View/Lógica proposto pelo MVVM, adaptado para uma
Web API REST, que não possui camada de View):

```
EnergyMonitor.Api              -> Controllers, autenticação JWT, middlewares, Swagger (camada de apresentação/exposição)
EnergyMonitor.Application      -> DTOs, regras de negócio (Services), validações (FluentValidation)
EnergyMonitor.Domain           -> Entidades e contratos de repositório (independente de infraestrutura)
EnergyMonitor.Infrastructure   -> EF Core, DbContext, Migrations, implementação dos repositórios
EnergyMonitor.Tests            -> Testes unitários (Services) e de integração (Endpoints)
```

## Principais funcionalidades técnicas implementadas

- **Autenticação e autorização (JWT)**: `POST /api/auth/register`, `POST /api/auth/login`.
  Endpoints de escrita em `Equipamentos` exigem o papel `Admin`.
- **Paginação** em todos os endpoints de listagem (`pageNumber`, `pageSize`, máximo 50 itens).
- **Validações avançadas** com FluentValidation (regras de negócio, formatos, limites).
- **Tratamento global de exceções** via middleware (`ExceptionHandlingMiddleware`), retornando
  respostas padronizadas (400/401/404/500) sem expor detalhes internos.
- **Otimização de consultas**: índices compostos no EF Core, `AsNoTracking()` em leituras,
  agregações (`GROUP BY`/`SUM`) executadas no banco para os relatórios.
- **Migrations do EF Core** incluídas (`InitialCreate`), aplicadas automaticamente ao iniciar a API.
- **Docker**: `Dockerfile` da API + `docker-compose.yml` com SQL Server.
- **Testes automatizados** (xUnit): unitários (regras de negócio dos Services com Moq) e de
  integração (endpoints reais via `WebApplicationFactory` com banco InMemory).

## Endpoints disponíveis

| Método | Rota                                   | Autenticação      | Descrição                                              |
|--------|-----------------------------------------|-------------------|----------------------------------------------------------|
| POST   | `/api/auth/register`                   | Anônimo           | Cadastra um usuário                                      |
| POST   | `/api/auth/login`                      | Anônimo           | Autentica e retorna o token JWT                          |
| GET    | `/api/equipamentos`                    | JWT               | Lista equipamentos (paginado, filtros tipo/ativo)        |
| GET    | `/api/equipamentos/{id}`               | JWT               | Detalha um equipamento                                   |
| POST   | `/api/equipamentos`                    | JWT (Admin)       | Cadastra um equipamento                                  |
| PUT    | `/api/equipamentos/{id}`               | JWT (Admin)       | Atualiza um equipamento                                  |
| DELETE | `/api/equipamentos/{id}`               | JWT (Admin)       | Remove um equipamento                                    |
| GET    | `/api/leituras`                        | JWT               | Lista leituras (paginado, filtros equipamento/período)   |
| GET    | `/api/leituras/{id}`                   | JWT               | Detalha uma leitura                                      |
| POST   | `/api/leituras`                        | JWT               | Registra leitura de sensor (pode gerar alerta automático)|
| GET    | `/api/alertas`                         | JWT               | Lista alertas (paginado, filtros status/equipamento)     |
| GET    | `/api/alertas/{id}`                    | JWT               | Detalha um alerta                                        |
| PATCH  | `/api/alertas/{id}/resolver`           | JWT               | Marca um alerta como resolvido                           |
| GET    | `/api/relatorios/consumo-por-equipamento`| JWT             | Relatório agregado de consumo por equipamento             |
| GET    | `/api/relatorios/consumo-total`        | JWT               | Consumo total agregado, com filtro de período             |

Documentação interativa completa disponível via **Swagger** em `/swagger` após executar a API.

## Como executar

### Opção 1 — Docker (recomendado)

```bash
docker compose up --build
```

A API ficará disponível em `http://localhost:8080/swagger`. O SQL Server é iniciado
automaticamente em container e as migrations são aplicadas no startup da API.

### Opção 2 — Visual Studio / .NET CLI local

1. Configure a connection string em `src/EnergyMonitor.Api/appsettings.Development.json`
   (já configurada para o **LocalDB do Visual Studio**) ou aponte para o **banco Oracle da FIAP**,
   trocando o provider do EF Core conforme necessário.
2. Restaure os pacotes e aplique as migrations:

```bash
dotnet restore
dotnet ef database update --project src/EnergyMonitor.Infrastructure --startup-project src/EnergyMonitor.Api
```

3. Execute a API:

```bash
dotnet run --project src/EnergyMonitor.Api
```

> **Nota:** a migration `InitialCreate` já está incluída no projeto. Caso seu ambiente
> apresente qualquer incompatibilidade ao aplicá-la (por exemplo, versão diferente do
> EF Core), basta remover os arquivos em `src/EnergyMonitor.Infrastructure/Migrations`
> e gerar novamente com `dotnet ef migrations add InitialCreate --project src/EnergyMonitor.Infrastructure --startup-project src/EnergyMonitor.Api`.

### Executando os testes

```bash
dotnet test
```

## Fluxo de teste sugerido (Postman/Insomnia)

1. `POST /api/auth/register` com `"role": "Admin"` para criar um usuário administrador.
2. `POST /api/auth/login` para obter o token JWT e usá-lo no header `Authorization: Bearer {token}`.
3. `POST /api/equipamentos` para cadastrar um equipamento (ex.: limite de 10 kWh).
4. `POST /api/leituras` enviando um consumo acima do limite (ex.: 16 kWh) — observe a criação
   automática de um alerta e a desativação automática do equipamento.
5. `GET /api/alertas` para visualizar o alerta gerado e `PATCH /api/alertas/{id}/resolver` para resolvê-lo.
6. `GET /api/relatorios/consumo-por-equipamento` para ver o relatório agregado.

A coleção completa do Postman está em `postman_collection.json`, na raiz do projeto.
