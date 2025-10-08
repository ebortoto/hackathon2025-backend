using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProgramaRecompensas.Controllers;

public class LoginController : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Index()
    {
        return View("~/Views/Auth/Login.cshtml");
    }
}
