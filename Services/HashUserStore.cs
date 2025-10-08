using System.Security.Cryptography;
using System.Text;

namespace ProgramaRecompensas.Services;

public class HashUserStore
{
    // Banco de dados simulado de hashes de usuários
    // Em produção, isso deveria estar em um banco de dados real
    private readonly Dictionary<string, UserInfo> _userHashes = new();

    public HashUserStore()
    {
        // Adicionar alguns usuários de exemplo
        AddUser("admin", "senha123", new[] { "Admin" });
        AddUser("user", "senha456", new[] { "User" });
    }

    /// <summary>
    /// Adiciona um novo usuário ao banco de hashes
    /// </summary>
    /// <param name="username">Nome de usuário</param>
    /// <param name="password">Senha em texto plano</param>
    /// <param name="roles">Roles do usuário</param>
    public void AddUser(string username, string password, string[] roles)
    {
        var credentials = $"{username}:{password}";
        var hash = ComputeHash(credentials);
        _userHashes[hash] = new UserInfo { Username = username, Roles = roles };
    }

    public UserInfo? ValidateUser(string username, string password)
    {
        // Criar string no formato usuario:senha
        var credentials = $"{username}:{password}";
        
        // Gerar hash
        var hash = ComputeHash(credentials);
        
        // Validar contra o banco de hashes
        if (_userHashes.TryGetValue(hash, out var userInfo))
        {
            return userInfo;
        }
        return null;
    }

    public string ComputeHash(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public class UserInfo
    {
        public string Username { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}
