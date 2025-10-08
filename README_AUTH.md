# Sistema de Autenticação Customizado com JWT

## Visão Geral
Este sistema implementa uma autenticação customizada onde:
1. O frontend envia usuário e senha em JSON
2. O backend cria o hash SHA256 Base64 do formato `usuario:senha`
3. O hash é comparado contra um banco de hashes de usuários
4. Um JWT é gerado e armazenado em um cookie HttpOnly
5. O JWT é usado automaticamente em requisições seguras

## Estrutura do Projeto

### Modelos
- **LoginRequest.cs**: Modelo para receber username e password

### Serviços
- **HashUserStore.cs**: Armazena e valida hashes de usuários
  - Banco de dados simulado em memória
  - Recebe usuário e senha
  - Gera hash SHA256 em Base64 do formato `usuario:senha`
  - Compara contra hashes armazenados
  
- **JwtService.cs**: Gera tokens JWT
  - Configura claims (username, roles)
  - Define tempo de expiração
  - Assina com chave secreta

### Controllers
- **AuthController.cs**: Gerencia autenticação
  - `[AllowAnonymous] GET /Auth/Login`: Renderiza página de login
  - `[AllowAnonymous] POST /Auth/Login`: Valida hash e retorna JWT em cookie
  - `POST /Auth/Logout`: Remove cookie de autenticação
  - `[Authorize] GET /Auth/Profile`: Endpoint protegido que retorna informações do usuário

### Views
- **Login.cshtml**: Página de login com:
  - Formulário de usuário e senha
  - JavaScript que envia credenciais via JSON
  - Backend processa e gera hash para validação

## Configuração

### appsettings.json
```json
{
  "JwtSettings": {
    "SecretKey": "sua-chave-secreta-muito-segura-com-pelo-menos-32-caracteres",
    "Issuer": "ProgramaRecompensas",
    "Audience": "ProgramaRecompensasClient",
    "ExpirationMinutes": "60"
  }
}
```

### Program.cs
Configurações importantes:
- Autenticação JWT Bearer
- Leitura de token do cookie `AuthToken`
- Fallback para header Authorization se cookie não existir

## Usuários de Teste

O sistema vem com dois usuários pré-configurados:

| Usuário | Senha     | Roles |
|---------|-----------|-------|
| admin   | senha123  | Admin |
| user    | senha456  | User  |

## Fluxo de Autenticação

1. **Login**:
   - Usuário acessa `/Login`
   - Preenche usuário e senha
   - JavaScript envia credenciais via POST para `/api/Auth/login`
   - Backend recebe usuário e senha
   - Backend gera hash SHA256 de `usuario:senha` em Base64
   - Hash é validado contra banco de hashes
   - Se válido, JWT é gerado e armazenado em cookie HttpOnly

2. **Requisições Autenticadas**:
   - Cookie `AuthToken` é enviado automaticamente pelo navegador
   - Middleware JWT lê o token do cookie
   - Token é validado e claims são extraídos
   - Endpoint `[Authorize]` só aceita requisições com JWT válido

3. **Logout**:
   - POST para `/Auth/Logout`
   - Cookie é removido

## Segurança

### Cookie Settings
- **HttpOnly**: Protege contra ataques XSS
- **Secure**: Apenas transmitido via HTTPS (em produção)
- **SameSite.Strict**: Protege contra CSRF

### JWT
- Assinado com HMAC SHA256
- Validade de 1 hora (configurável)
- Inclui claims de username e roles

## Endpoints

### Swagger UI
- `GET /swagger` - Interface Swagger para testar a API

### Views (Interface Web)
- `GET /Login` - Página de login HTML

### API Públicos (AllowAnonymous)
- `POST /api/Auth/login` - Endpoint de autenticação
- `GET /api/Auth/login-page` - Retorna view de login
- `POST /api/Auth/generate-hash` - Gera hash SHA256 para desenvolvimento

### API Protegidos (Requerem JWT)
- `GET /api/Auth/profile` - Informações do usuário autenticado
- `POST /api/Auth/logout` - Logout

### Exemplo de requisição protegida:
```csharp
[Authorize]
[HttpGet]
public IActionResult MinhaActionProtegida()
{
    var username = User.Identity?.Name;
    var roles = User.Claims
        .Where(c => c.Type == ClaimTypes.Role)
        .Select(c => c.Value)
        .ToArray();
    
    return Ok(new { username, roles });
}
```

## Testando

### Via Interface Web
1. Execute a aplicação: `dotnet run --project ProgramaRecompensas.csproj`
2. Acesse: http://localhost:5018/Login
3. Use credenciais de teste (admin/senha123 ou user/senha456)
4. Após login, o cookie AuthToken será criado

### Via Swagger
1. Execute a aplicação: `dotnet run --project ProgramaRecompensas.csproj`
2. Acesse: http://localhost:5018/swagger
3. Teste os endpoints:
   - **POST /api/Auth/login** - Fazer login com hash
   - **GET /api/Auth/profile** - Ver perfil (requer autenticação)
   - **POST /api/Auth/logout** - Fazer logout

#### Como testar no Swagger:
1. Use o endpoint `/api/Auth/login` com o hash gerado
2. Copie o token JWT retornado
3. Clique no botão "Authorize" (cadeado) no topo do Swagger
4. Digite: `Bearer {seu-token-aqui}`
5. Agora pode testar endpoints protegidos como `/api/Auth/profile`

## Adicionando Novos Usuários

Edite `Services/HashUserStore.cs` no construtor e use o método `AddUser`:

```csharp
public HashUserStore()
{
    // Usuários pré-configurados
    AddUser("admin", "senha123", new[] { "Admin" });
    AddUser("user", "senha456", new[] { "User" });
    
    // Adicionar novos usuários
    AddUser("joao", "minhasenha", new[] { "User" });
    AddUser("maria", "outrasenha", new[] { "Admin", "Manager" });
}
```

O método `AddUser` automaticamente:
1. Cria string no formato `usuario:senha`
2. Gera hash SHA256 Base64
3. Armazena no banco de hashes

**Nota**: Em produção, implemente um banco de dados real e hash mais robusto (bcrypt, argon2, etc). Este sistema com SHA256 é adequado para validação de hashes pré-computados, mas em produção você deve usar algoritmos específicos para senhas.

### Gerando Hashes para o Banco de Dados

Para gerar hashes que serão armazenados no banco de dados, use o endpoint `/api/Auth/generate-hash`:

```bash
curl -X POST http://localhost:5018/api/Auth/generate-hash \
  -H "Content-Type: application/json" \
  -d '{"username":"novouser","password":"minhasenha"}'
```

Resposta:
```json
{
  "credentials": "novouser:minhasenha",
  "hash": "AbCdEfGhIjKlMnOpQrStUvWxYz1234567890==",
  "message": "Hash gerado com sucesso. Use este hash para adicionar no banco de dados."
}
```

Este hash pode ser armazenado diretamente no banco de dados para validação futura.

## Como o Frontend Deve Enviar Requisições

### Enviando Login
```javascript
const response = await fetch('/api/Auth/login', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({ 
        username: 'admin',
        password: 'senha123'
    })
});

const result = await response.json();
// Cookie AuthToken é criado automaticamente
// Token também retornado no body: result.token
```

**Nota**: O backend recebe usuário e senha, gera o hash internamente no formato `usuario:senha` usando SHA256 Base64, e valida contra o banco de hashes.

### Fazendo Requisições Autenticadas
```javascript
// Opção 1: O cookie é enviado automaticamente
const response = await fetch('/api/Auth/profile', {
    credentials: 'include' // garante envio do cookie
});

// Opção 2: Usando Header Authorization
const response = await fetch('/api/Auth/profile', {
    headers: {
        'Authorization': `Bearer ${token}`
    }
});
```

## Swagger / OpenAPI

A aplicação inclui documentação completa da API via Swagger:

- **URL**: http://localhost:5018/swagger
- **Documentação interativa** com todos os endpoints
- **Teste direto** de requisições
- **Autenticação JWT** integrada (botão Authorize)
- **Schemas** de request/response

### Usando JWT no Swagger
1. Faça login via `/api/Auth/login` e copie o token
2. Clique no botão **"Authorize"** (cadeado verde)
3. Digite: `Bearer {seu-token}`
4. Clique em "Authorize"
5. Teste endpoints protegidos
