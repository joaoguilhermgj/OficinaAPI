# OficinaAPI

Sistema de gestão de oficina mecânica, com API em .NET e um painel web simples. Projeto de portfólio.

Funcionários fazem login e cadastram **clientes** e seus **veículos**. Ações sensíveis, como remover registros e criar usuários, são restritas ao perfil **Admin**.

## Telas

**Login**

![Tela de login](docs/login.png)

**Veículos**: lista com status de cada veículo e ações de editar e remover

![Lista de veículos](docs/veiculos.png)

**Clientes**: lista com CPF formatado e acesso à ficha de cada cliente

![Lista de clientes](docs/clientes.png)

> Os dados das telas são fictícios.

## Tecnologias

- **Back-end:** .NET 10, ASP.NET Core (Minimal API), Entity Framework Core, SQL Server
- **Autenticação:** ASP.NET Core Identity + JWT, com perfis de acesso
- **Testes:** xUnit + Moq
- **Front-end:** HTML, CSS e JavaScript puro (sem framework)
- **Documentação da API:** Swagger

## Arquitetura

O back-end é dividido em camadas:

| Projeto | Responsabilidade |
|---|---|
| **Oficina.Domain** | Entidades e enums. Não depende de nenhuma outra camada. |
| **Oficina.Application** | DTOs, interfaces e regras de negócio (services) |
| **Oficina.Infrastructure** | EF Core, repositórios, Identity e geração do token JWT |
| **Oficina.API** | Endpoints, middleware de erros e configuração |
| **Oficina.Tests** | Testes unitários dos services |
| **Oficina.Web** | Painel web que consome a API |

## Funcionalidades

**Autenticação e permissões**
- Login com email e senha, que devolve um token JWT
- Dois perfis: `Admin` e `Funcionario`
- Bloqueio da conta por 15 minutos após 5 tentativas de login erradas
- O primeiro Admin é criado automaticamente na inicialização, a partir do User Secrets

**Clientes**
- CPF validado pelos dígitos verificadores e salvo só com números
- Não permite dois clientes com o mesmo CPF
- Telefone e email opcionais
- Não permite remover um cliente que ainda tem veículos

**Veículos**
- Todo veículo pertence a um cliente (1 cliente → N veículos)
- A placa é normalizada antes de salvar (`abc-1d23`, `ABC 1D23` e `ABC1D23` são a mesma placa)
- Não permite duas vezes a mesma placa
- A quilometragem não pode diminuir na atualização
- Todo veículo novo começa com o status `Disponivel`
- Validação de ano, quilometragem, tipo e status

**Tratamento de erros**
- Um middleware global devolve os erros no formato `ProblemDetails`: `400` para erros de validação e `500` genérico para falhas inesperadas, sem expor detalhes internos

## Endpoints

Todas as rotas, exceto o login, exigem o header `Authorization: Bearer {token}`.

| Método | Rota | Descrição | Acesso |
|---|---|---|---|
| POST | `/api/auth/login` | Faz login e devolve o token | Público |
| POST | `/api/auth/usuarios` | Cria um usuário | Admin |
| GET | `/api/clientes` | Lista os clientes | Logado |
| GET | `/api/clientes/{id}` | Busca um cliente com seus veículos | Logado |
| POST | `/api/clientes` | Cadastra um cliente | Logado |
| PUT | `/api/clientes/{id}` | Atualiza um cliente | Logado |
| DELETE | `/api/clientes/{id}` | Remove um cliente | Admin |
| GET | `/api/veiculos` | Lista os veículos | Logado |
| GET | `/api/veiculos/{id}` | Busca um veículo | Logado |
| POST | `/api/veiculos` | Cadastra um veículo | Logado |
| PUT | `/api/veiculos/{id}` | Atualiza um veículo | Logado |
| DELETE | `/api/veiculos/{id}` | Remove um veículo | Admin |

## Como rodar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (o projeto usa `localhost\SQLEXPRESS` por padrão)
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`
- Para o front-end: VS Code com a extensão **Live Server**

### 1. Configurar os segredos

A chave do JWT e o Admin inicial **não ficam no repositório**. Configure-os com o User Secrets, a partir da pasta da solução:

```bash
dotnet user-secrets set "JwtSettings:ChaveSecreta" "uma-chave-aleatoria-com-pelo-menos-32-caracteres" --project Oficina.API
dotnet user-secrets set "AdminInicial:Nome" "Administrador" --project Oficina.API
dotnet user-secrets set "AdminInicial:Email" "admin@exemplo.com" --project Oficina.API
dotnet user-secrets set "AdminInicial:Senha" "UmaSenhaForte@123" --project Oficina.API
```

- A chave precisa ter **pelo menos 32 caracteres**, porque o token é assinado com HMAC-SHA256.
- A senha precisa ter 8 caracteres ou mais, com letra maiúscula, letra minúscula, número e símbolo.

### 2. Criar o banco

Se o seu SQL Server for diferente, ajuste a connection string em `Oficina.API/appsettings.json`. Depois:

```bash
dotnet ef database update --project Oficina.Infrastructure --startup-project Oficina.API
```

### 3. Rodar a API

```bash
dotnet run --project Oficina.API --launch-profile https
```

O Swagger fica em `https://localhost:7277/swagger`. Para testar rotas protegidas, faça login em `/api/auth/login`, clique em **Authorize** e cole o token.

### 4. Rodar o front-end

1. Abra a pasta `Oficina.Web` no VS Code.
2. Clique com o botão direito em `index.html` e escolha **Open with Live Server**.
3. Entre com o email e a senha do Admin configurados no passo 1.

O front usa a API em `https://localhost:7277` (definido em `Oficina.Web/js/api.js`). O CORS da API libera as origens `http://localhost:5500` e `http://127.0.0.1:5500`.

### 5. Rodar os testes

```bash
dotnet test
```

## Próximos passos

- [ ] Ordens de serviço, peças e serviços
- [ ] Docker
- [ ] Deploy
