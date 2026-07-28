using Authentication.JwtBearer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.JwtBearer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(JwtService jwtService) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login()
    {
        var token = jwtService.GenerateToken();

        return Ok(new
        {
            message = "Login realizado com sucesso!",
            token
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        return Ok(new
        {
            message = "Logout realizado com sucesso! Certifique-se de remover o token no cliente."
        });
    }
}