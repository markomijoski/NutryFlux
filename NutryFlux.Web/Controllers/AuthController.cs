using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthMapper _authMapper;

    public AuthController(AuthMapper authMapper)
    {
        _authMapper = authMapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authMapper.RegisterAsync(request);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authMapper.LoginAsync(request);
        return Ok(result);
    }
}