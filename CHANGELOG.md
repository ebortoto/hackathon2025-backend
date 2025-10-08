# Resumo das Alterações - Autenticação Simplificada

## O que mudou?

### ANTES (Hash no Frontend)
- Frontend gerava hash SHA256 de `usuario:senha`
- Backend recebia apenas o hash
- Mais complexo para o frontend

### AGORA (Hash no Backend) ✅
- Frontend envia `username` e `password` em JSON
- Backend gera o hash SHA256 de `usuario:senha`
- Backend valida contra banco de hashes
- Mais simples e seguro

## Arquivos Modificados

### 1. Models/LoginRequest.cs
```csharp
// ANTES
public string CredentialsHash { get; set; }

// AGORA
public string Username { get; set; }
public string Password { get; set; }
```

### 2. Services/HashUserStore.cs
```csharp
// ANTES
public UserInfo? ValidateUserHash(string credentialsHash)

// AGORA
public UserInfo? ValidateUser(string username, string password)
{
    var credentials = $"{username}:{password}";
    var hash = ComputeHash(credentials);
    return ValidateAgainstDatabase(hash);
}

// NOVO: Método helper
public void AddUser(string username, string password, string[] roles)
```

### 3. Controllers/AuthController.cs
```csharp
// ANTES
public IActionResult Login([FromBody] LoginRequest request)
{
    _userStore.ValidateUserHash(request.CredentialsHash);
}

// AGORA
public IActionResult Login([FromBody] LoginRequest request)
{
    _userStore.ValidateUser(request.Username, request.Password);
}

// NOVO: Endpoint para gerar hashes
[HttpPost("generate-hash")]
public IActionResult GenerateHash([FromBody] LoginRequest request)
```

### 4. Views/Auth/Login.cshtml
```javascript
// ANTES
const credentials = username + ':' + password;
const hash = await computeSHA256(credentials);
body: JSON.stringify({ credentialsHash: hash })

// AGORA
body: JSON.stringify({ 
    username: username,
    password: password
})
```

## Novos Recursos

### 1. Método AddUser Simplificado
```csharp
// Adicionar usuários ficou mais fácil
AddUser("joao", "senha123", new[] { "User" });
```

### 2. Endpoint para Gerar Hashes (Dev/Debug)
```bash
POST /api/Auth/generate-hash
{
  "username": "teste",
  "password": "senha"
}

# Retorna o hash para armazenar no banco
```

### 3. Exemplo de Integração com Banco de Dados
- Arquivo: `Services/DatabaseHashUserStore.Example.cs`
- Mostra como migrar para Entity Framework
- Template de model e migrations

## Fluxo Completo Atualizado

```
1. Frontend: Usuário digita "admin" e "senha123"
   ↓
2. Frontend: Envia JSON { username: "admin", password: "senha123" }
   ↓
3. Backend: Recebe credenciais
   ↓
4. Backend: Gera hash SHA256("admin:senha123") = "xyz123..."
   ↓
5. Backend: Busca hash "xyz123..." no banco de dados
   ↓
6. Backend: Se encontrado, gera JWT e armazena em cookie
   ↓
7. Cliente: Recebe cookie AuthToken automaticamente
```

## Vantagens da Nova Abordagem

✅ **Mais Simples**: Frontend só envia username/password  
✅ **Mais Seguro**: Lógica de hash centralizada no backend  
✅ **Mais Flexível**: Fácil mudar algoritmo de hash no futuro  
✅ **Pronto para DB**: Estrutura preparada para banco de dados  
✅ **Debug Fácil**: Endpoint para gerar hashes de teste  

## Como Testar

### 1. Via Interface Web
```
http://localhost:5018/Login
Username: admin
Password: senha123
```

### 2. Via Swagger
```
http://localhost:5018/swagger
POST /api/Auth/login
{
  "username": "admin",
  "password": "senha123"
}
```

### 3. Via cURL
```bash
curl -X POST http://localhost:5018/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"senha123"}'
```

## Próximos Passos (Migração para Produção)

1. **Instalar Entity Framework**
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```

2. **Criar DbContext e Model**
   - Ver exemplo em `DatabaseHashUserStore.Example.cs`

3. **Substituir HashUserStore**
   - Trocar `AddSingleton<HashUserStore>()` por
   - `AddScoped<DatabaseHashUserStore>()`

4. **Considerar bcrypt/argon2**
   - SHA256 é ok para hashes pré-computados
   - Para senhas novas, usar bcrypt ou argon2

5. **Adicionar HTTPS obrigatório**
   - Em produção, sempre usar HTTPS
   - Cookie Secure = true

## Segurança

⚠️ **Importante**: 
- Este sistema é adequado para validar hashes pré-computados
- SHA256 não é ideal para hashing de senhas (use bcrypt/argon2)
- Sempre use HTTPS em produção
- Considere rate limiting no endpoint de login
- Implemente log de tentativas falhas
- Adicione captcha após várias tentativas

## Suporte

Para dúvidas, consulte:
- `README_AUTH.md` - Documentação completa
- `/swagger` - Documentação interativa da API
- `DatabaseHashUserStore.Example.cs` - Exemplo com banco de dados
