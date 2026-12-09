# 🏓 PingPong API

![CI](https://github.com/devsamuca/ping-pong/actions/workflows/ci.yaml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Minimal%20API-239120?logo=csharp&logoColor=white)
![Swagger](https://img.shields.io/badge/OpenAPI-Swagger-85EA2D?logo=swagger&logoColor=black)

API minimalista em **ASP.NET Core (.NET 10)** que responde a um `ping` com um `pong`. É um projeto pequeno de portfólio, feito para mostrar como organizo uma API: endpoints separados por responsabilidade, documentação com OpenAPI, tratamento de erros padronizado e integração contínua com GitHub Actions.

## ✨ Destaques

- **Minimal APIs** com agrupamento de rotas (`MapGroup`) e metadados de OpenAPI (`WithName`, `WithSummary`, `Produces`)
- **Configuração organizada** em extension methods (`ConfigureBuilder` / `ConfigureApp`), o que deixa o `Program.cs` com poucas linhas
- **Swagger / OpenAPI** com Swashbuckle para documentar e testar a API
- **Erros padronizados** com `ProblemDetails` (RFC 9457), `UseExceptionHandler` e `UseStatusCodePages`
- **CORS** aberto a qualquer origem, mas só para requisições `GET` e os cabeçalhos `Accept` e `Content-Type`
- **Respostas tipadas** com `record` (`PingResponse`)
- **CI** com GitHub Actions: restore, build e test a cada push ou pull request na `main`
- **Testes de integração** com xUnit e `WebApplicationFactory`, cobrindo o endpoint, o Swagger, o CORS e as respostas de erro

## 🧱 Estrutura

```
ping-pong/
├── .github/workflows/ci.yaml      # Pipeline de CI
├── PingPong.Api/
│   ├── Configurations/            # Configuração de serviços e do pipeline HTTP
│   ├── Endpoints/                 # Definição das rotas
│   ├── Responses/                 # Contratos de resposta
│   └── Program.cs
├── PingPong.Test/                 # Testes de integração (xUnit)
└── PingPong.slnx
```

## 🔌 Endpoint

| Método | Rota    | Descrição                                                                  |
|--------|---------|----------------------------------------------------------------------------|
| GET    | `/ping` | Retorna `Pong!`, um tempo em milissegundos e a data e hora da requisição |

**Exemplo de resposta**

```json
{
  "message": "Pong!",
  "elapsedTime": 0,
  "requestDate": "2026-12-08T10:30:00.1234567-03:00"
}
```

O `elapsedTime` é medido com `Stopwatch` dentro do handler e quase sempre vale `0`, porque o endpoint faz muito pouco trabalho. O `requestDate` usa o horário local do servidor, com o fuso.

## 🚀 Como executar

**Pré-requisito:** [.NET SDK 10](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/devsamuca/ping-pong.git
cd ping-pong
dotnet run --project PingPong.Api
```

A API sobe em `http://localhost:5150`. Para abrir a documentação interativa, acesse **http://localhost:5150/swagger**.

```bash
curl http://localhost:5150/ping
```

### Testes

```bash
dotnet test PingPong.slnx
```

## 🛠️ Tecnologias

- C# / .NET 10
- ASP.NET Core Minimal APIs
- Swashbuckle (Swagger / OpenAPI)
- xUnit e Coverlet
- GitHub Actions
