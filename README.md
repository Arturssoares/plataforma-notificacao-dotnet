# Notification Platform (.NET 10) — Clean Architecture + Retry + DLQ + HealthChecks + OpenTelemetry + CI/CD

- **Clean Architecture** (Domínio / Aplicação / Infraestrutura / API / Worker)
- **EF Core + SQL Server**
- **JWT Authentication**
- **FluentValidation**
- **RabbitMQ**
- **Retry com backoff exponencial**
- **Dead Letter Queue (DLQ)**
- **Rate limiting por destinatário/canal**
- **Templates de mensagem**
- **Migrations reais**
- **Health Checks**
- **OpenTelemetry (logs/traces/metrics)**
- **Serilog**
- **GitHub Actions (build + test)**
- **Docker + Docker Compose**
- **xUnit**

---

## Arquitetura

### Componentes
- **Notification.Api**  
  Recebe requisições, valida entrada, persiste dados, aplica regras e publica mensagens na fila principal.

- **Notification.Worker**  
  Consome notificações da fila, processa envio, aplica retry com backoff e move para DLQ quando excede tentativas.

- **SQL Server**  
  Persiste templates, notificações, histórico de processamento e rate limits.

- **RabbitMQ**  
  Fila principal de processamento e fila DLQ.

---

## Diagrama (Mermaid)

```mermaid
flowchart LR
  C[Cliente / Front] -->|JWT| API[Notification API]
  API --> SQL[(SQL Server)]
  API --> MQ[(Fila Principal)]
  MQ --> WK[Notification Worker]
  WK -->|sucesso| SQL
  WK -->|falha + retry| MQ
  WK -->|excedeu tentativas| DLQ[(Dead Letter Queue)]
```

---

## Rodar com Docker

```bash
docker-compose up --build
```

### URLs
- API: `http://localhost:7101`
- Swagger: `http://localhost:7101/swagger`
- Health: `http://localhost:7101/health`
- RabbitMQ UI: `http://localhost:15673` (`guest/guest`)

---

## Fluxo rápido

### 1) Gerar token
POST `http://localhost:7101/api/auth/token`

```json
{ "usuario": "usuario", "senha": "123" }
```

### 2) Criar template
POST `http://localhost:7101/api/templates`

```json
{
  "nome": "BoasVindas",
  "assunto": "Bem-vindo",
  "conteudo": "Olá {{nome}}, seja bem-vindo à plataforma."
}
```

### 3) Enfileirar notificação
POST `http://localhost:7101/api/notificacoes`

```json
{
  "canal": "Email",
  "destinatario": "cliente@teste.com",
  "templateNome": "BoasVindas",
  "dados": {
    "nome": "Artur"
  }
}
```

### 4) Consultar status / histórico
- `GET /api/notificacoes/{id}`
- `GET /api/notificacoes/dlq`
- `GET /api/notificacoes/processamentos`

---

## Health Checks
- `/health` retorna status da API
- verifica SQL Server
- verifica RabbitMQ (básico por conexão)
- endpoint ideal para Docker / orquestração

---

## OpenTelemetry
- tracing da API
- métricas ASP.NET Core
- exportação para console

---

## CI/CD
Workflow de GitHub Actions em:
- `.github/workflows/ci.yml`

Executa:
- restore
- build
- test

---

## Migrations
Para gerar/aplicar migrations locais:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial -p ./src/Notification.Infraestrutura -s ./src/Notification.Api
dotnet ef database update -p ./src/Notification.Infraestrutura -s ./src/Notification.Api
```

---

