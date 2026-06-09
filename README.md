# TaskFlow

API REST em .NET 10 para gerenciamento de tarefas, com arquitetura em camadas separando **Controllers** (Comunicacao) e **Services** (Regras de Negocio).

Repositorio: [https://github.com/diegobressler/TaskFlow](https://github.com/diegobressler/TaskFlow)

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- FluentValidation
- Swashbuckle (Swagger)
- Arquitetura em camadas (API, Services, Communication, Domain, Infrastructure, Exception)

## Estrutura do projeto

```
TaskFlow/
├── src/
│   ├── TaskFlow.API/              # Controllers, Filters, Middleware
│   ├── TaskFlow.Services/         # Regras de negocio (Services)
│   ├── TaskFlow.Communication/    # Requests, Responses, Enums
│   ├── TaskFlow.Domain/           # Entidade TaskItem, ITaskRepository
│   ├── TaskFlow.Infrastructure/   # Repositorio em memoria
│   └── TaskFlow.Exception/        # Excecoes e mensagens localizadas
```

## Como rodar

### Pre-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Executar a API

```bash
cd src/TaskFlow.API
dotnet run --launch-profile http
```

A API estara disponivel em `http://localhost:5045`.

### Acessar o Swagger

```
http://localhost:5045/swagger
```

## Endpoints

| Metodo | Endpoint | Descricao | Status |
|--------|----------|-----------|--------|
| POST | `/api/tasks` | Criar uma nova tarefa | 201 |
| GET | `/api/tasks` | Listar todas as tarefas | 200 |
| GET | `/api/tasks/{id}` | Buscar tarefa pelo ID | 200 / 404 |
| PUT | `/api/tasks/{id}` | Atualizar uma tarefa | 200 / 400 / 404 |
| DELETE | `/api/tasks/{id}` | Excluir uma tarefa | 204 / 404 |

## Modelo Task

| Campo | Tipo | Obrigatorio | Validacao |
|-------|------|-------------|-----------|
| id | GUID | Sim | Gerado automaticamente |
| name | string | Sim | Maximo 100 caracteres |
| description | string | Nao | Maximo 500 caracteres |
| priority | string | Sim | `high`, `medium`, `low` |
| dueDate | DateTime | Sim | Nao pode ser no passado (criacao) |
| status | string | Sim | `pending`, `inProgress`, `completed` |

## Regras de negocio

- Nome obrigatorio e com no maximo 100 caracteres
- Data limite nao pode ser no passado na criacao
- Prioridade e status devem ser valores permitidos
- Mensagens de erro localizadas (en / pt-BR via header `Accept-Language`)

## Exemplo de uso

### Criar tarefa

```bash
curl -X POST http://localhost:5045/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"name":"Estudar C#","description":"Revisar API REST","priority":"high","dueDate":"2026-12-31T23:59:59Z","status":"pending"}'
```

Resposta (201):

```json
{ "id": "2895fc54-9793-428d-b0c0-d6cf6caefe00" }
```

### Listar tarefas

```bash
curl http://localhost:5045/api/tasks
```

### Buscar por ID

```bash
curl http://localhost:5045/api/tasks/{id}
```

### Atualizar tarefa

```bash
curl -X PUT http://localhost:5045/api/tasks/{id} \
  -H "Content-Type: application/json" \
  -d '{"name":"Estudar C# Avancado","priority":"medium","dueDate":"2026-12-31T23:59:59Z","status":"inProgress"}'
```

### Excluir tarefa

```bash
curl -X DELETE http://localhost:5045/api/tasks/{id}
```

## Status codes

| Status | Quando |
|--------|--------|
| 200 | Leitura e atualizacao bem-sucedidas |
| 201 | Tarefa criada |
| 204 | Exclusao sem conteudo |
| 400 | Dados invalidos |
| 404 | Tarefa nao encontrada |
| 500 | Erro interno |

## Portfolio

Este projeto faz parte do portfolio de Diego Bressler: [diegobressler](https://github.com/diegobressler).
