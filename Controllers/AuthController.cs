using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgramaRecompensas.Models;
using ProgramaRecompensas.Services;

namespace ProgramaRecompensas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : Controller
{
    private readonly HashUserStore _userStore;
    private readonly JwtService _jwtService;

    public AuthController(HashUserStore userStore, JwtService jwtService)
    {
        _userStore = userStore;
        _jwtService = jwtService;
    }

    [AllowAnonymous]
    [HttpGet("login-page")]
    public IActionResult Login()
    {
        return View();
    }

    /// <summary>
    /// Realiza login com usuário e senha
    /// </summary>
    /// <param name="request">Username e Password</param>
    /// <returns>JWT armazenado em cookie</returns>
    /// <response code="200">Login realizado com sucesso</response>
    /// <response code="400">Dados não fornecidos</response>
    /// <response code="401">Credenciais inválidas</response>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Usuário e senha são obrigatórios" });
        }

        // Validar usuário e senha (backend faz o hash)
        var userInfo = _userStore.ValidateUser(request.Username, request.Password);
        if (userInfo == null)
        {
            return Unauthorized(new { message = "Credenciais inválidas" });
        }

        // Gerar JWT
        var token = _jwtService.GenerateToken(userInfo.Username, userInfo.Roles);

        // Configurar opções do cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true, // Protege contra XSS - não acessível via JavaScript
            Secure = true, // Apenas HTTPS (em desenvolvimento, pode precisar false)
            SameSite = SameSiteMode.Strict, // Protege contra CSRF
            Expires = DateTimeOffset.UtcNow.AddHours(1), // Expira em 1 hora
            Path = "/", // Cookie válido para toda a aplicação
            IsEssential = true // Necessário para funcionamento da aplicação
        };

        // Armazenar JWT em cookie
        Response.Cookies.Append("AuthToken", token, cookieOptions);

        // Adicionar header Set-Cookie explicitamente na resposta
        Response.Headers.Append("Set-Cookie", 
            $"AuthToken={token}; Path=/; HttpOnly; Secure; SameSite=Strict; Max-Age=3600");

        return Ok(new
        {
            success = true,
            message = "Login realizado com sucesso",
            username = userInfo.Username,
            roles = userInfo.Roles,
            token = token, // Token também no body para uso em headers Authorization
            expiresIn = 3600 // segundos
        });
    }

    /// <summary>
    /// Realiza logout removendo o cookie de autenticação
    /// </summary>
    /// <returns>Mensagem de sucesso</returns>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("AuthToken");
        return Ok(new { message = "Logout realizado com sucesso" });
    }

    /// <summary>
    /// Retorna informações do perfil do usuário autenticado
    /// </summary>
    /// <returns>Username, roles e status de autenticação</returns>
    /// <response code="200">Informações do usuário</response>
    /// <response code="401">Não autenticado</response>
    [Authorize]
    [HttpGet("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Profile()
    {
        var username = User.Identity?.Name ?? "Desconhecido";
        var roles = User.Claims
            .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
            .Select(c => c.Value)
            .ToArray();

        return Ok(new
        {
            username = username,
            roles = roles,
            isAuthenticated = User.Identity?.IsAuthenticated ?? false
        });
    }

    /// <summary>
    /// Gera hash SHA256 Base64 para desenvolvimento/debug
    /// </summary>
    /// <param name="request">Username e Password</param>
    /// <returns>Hash gerado</returns>
    /// <response code="200">Hash gerado com sucesso</response>
    [AllowAnonymous]
    [HttpPost("generate-hash")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GenerateHash([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Usuário e senha são obrigatórios" });
        }

        var credentials = $"{request.Username}:{request.Password}";
        var hash = _userStore.ComputeHash(credentials);

        return Ok(new
        {
            credentials = credentials,
            hash = hash,
            message = "Hash gerado com sucesso. Use este hash para adicionar no banco de dados."
        });
    }
}
