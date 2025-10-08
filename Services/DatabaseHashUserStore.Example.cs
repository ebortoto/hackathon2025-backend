using System.Security.Cryptography;
using System.Text;

namespace ProgramaRecompensas.Services;

/// <summary>
/// Exemplo de como seria a integração com Entity Framework
/// Este é um exemplo para quando você migrar para um banco de dados real
/// </summary>
public class DatabaseHashUserStore
{
    // private readonly AppDbContext _context; // Injetar seu DbContext aqui

    public DatabaseHashUserStore()
    {
        // _context = context;
    }

    /// <summary>
    /// Valida usuário contra banco de dados
    /// </summary>
    public async Task<UserInfo?> ValidateUserAsync(string username, string password)
    {
        // Gerar hash das credenciais
        var credentials = $"{username}:{password}";
        var hash = ComputeHash(credentials);

        // Exemplo de query no banco de dados:
        // var user = await _context.Users
        //     .Where(u => u.PasswordHash == hash && u.Username == username)
        //     .FirstOrDefaultAsync();

        // if (user != null)
        // {
        //     return new UserInfo 
        //     { 
        //         Username = user.Username,
        //         Roles = user.Roles.Split(',') // assumindo roles separadas por vírgula
        //     };
        // }

        return null;
    }

    /// <summary>
    /// Adiciona novo usuário ao banco de dados
    /// </summary>
    public async Task<bool> AddUserAsync(string username, string password, string[] roles)
    {
        // Gerar hash
        var credentials = $"{username}:{password}";
        var hash = ComputeHash(credentials);

        // Exemplo de inserção no banco:
        // var user = new User
        // {
        //     Username = username,
        //     PasswordHash = hash,
        //     Roles = string.Join(",", roles),
        //     CreatedAt = DateTime.UtcNow
        // };
        //
        // _context.Users.Add(user);
        // await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Atualiza hash de senha de um usuário existente
    /// </summary>
    public async Task<bool> UpdatePasswordAsync(string username, string newPassword)
    {
        // var user = await _context.Users
        //     .FirstOrDefaultAsync(u => u.Username == username);
        //
        // if (user != null)
        // {
        //     var credentials = $"{username}:{newPassword}";
        //     user.PasswordHash = ComputeHash(credentials);
        //     await _context.SaveChangesAsync();
        //     return true;
        // }

        return false;
    }

    private string ComputeHash(string input)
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

/* 
 * EXEMPLO DE MODEL PARA ENTITY FRAMEWORK:
 * 
 * public class User
 * {
 *     public int Id { get; set; }
 *     public string Username { get; set; }
 *     public string PasswordHash { get; set; } // Hash SHA256 Base64 de "username:password"
 *     public string Roles { get; set; } // Ex: "Admin,User" ou use tabela de relacionamento
 *     public DateTime CreatedAt { get; set; }
 *     public DateTime? LastLogin { get; set; }
 *     public bool IsActive { get; set; }
 * }
 * 
 * MIGRATION:
 * dotnet ef migrations add AddUserAuthentication
 * dotnet ef database update
 * 
 * CONFIGURAÇÃO NO Program.cs:
 * builder.Services.AddDbContext<AppDbContext>(options =>
 *     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
 * builder.Services.AddScoped<DatabaseHashUserStore>();
 * 
 * Substitua HashUserStore por DatabaseHashUserStore no AuthController
 */
