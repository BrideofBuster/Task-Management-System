using TaskManagementSystem.DTO;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Interface
{
    public interface IAuthService
    {
        Task<User> Register(RegisterDto registerDto);
        Task<LoginResponseDto> Login(LoginDto loginDto);
        
    }
}
