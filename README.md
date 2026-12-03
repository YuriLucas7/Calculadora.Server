# Calculadora.Server

API ASP.NET Core (.NET 10) para o Hunter. O projeto segue a organização em `Controllers`, `Services`, `Repositories`, `Models` e `Validations`.

## Executar localmente

Execute `dotnet run --project Calculadora.Server.csproj`. A API atende em `http://localhost:8787`. A documentação OpenAPI está em `/openapi/v1.json` no ambiente de desenvolvimento.

Configure `MERCADO_LIVRE_ACCESS_TOKEN` no ambiente do processo para habilitar a consulta. A API inicia sem o token e a rota de pesquisa responde `503` até a configuração. O token precisa ser substituído quando expirar.

## Rotas

- `GET /health` verifica se a API está em execução.
- `GET /api/hunter/search?marketplace=mercadoLivre&q=kit%20potes&limit=24` retorna a lista de anúncios no formato consumido pelo Hunter.

## Publicação no Render

Crie um Web Service usando este repositório e o `Dockerfile`. Configure `/health` como caminho de verificação e defina estas variáveis no serviço:

| Variável | Valor |
| --- | --- |
| `MERCADO_LIVRE_ACCESS_TOKEN` | Token oficial de acesso do Mercado Livre. |
| `Cors__AllowedOrigins__0` | Origem HTTPS do frontend, sem barra ao final. |

No serviço estático da calculadora, defina `VITE_HUNTER_API_URL` com a origem HTTPS da API e gere um novo build. Mantenha as credenciais no serviço da API.
