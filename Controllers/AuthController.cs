using System.Collections.Immutable;
using System.CodeDom.Compiler;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SecureAPI.DTOs;
using SecureAPI.Models;
using SecureAPI.Services;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace SecureAPI.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController :ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
       _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
       var result = await _authService.RegisterAsync(dto);

       if(!result.Succeeded)
          return BadRequest(result.ErrorMessage);

        return Ok(new { message = "User registered successfully." });

    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
      var result = await _authService.LoginAsync(dto);

      if(!result.Succeeded)
        return BadRequest(result.ErrorMessage);

        return Ok(new {token = result.Token});

    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
  {
     var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue("sub");
          
    var email = User.FindFirstValue(ClaimTypes.Email);
    var name = User.FindFirstValue(ClaimTypes.Name);
  
    return Ok(new {userId , email , name});
  }

  
}