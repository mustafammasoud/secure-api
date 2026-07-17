using SecureAPI.DTOs;

namespace  SecureAPI.Services;

public interface IAuthService
{
     Task <AuthResult> RegisterAsync(RegisterDto dto);
     Task<AuthResult> LoginAsync(LoginDto dto);
}