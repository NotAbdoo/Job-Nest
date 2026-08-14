using System.Threading.Tasks;
using JobNest.BLL.DTOs;

namespace JobNest.BLL.Services
{
    public interface IAccountService
    {
        Task<UserDto?> ValidateUserCredentialsAsync(string email, string password);
        Task<(bool Success, string ErrorMessage, UserDto? User)> RegisterUserAsync(RegisterDto dto);
        Task<UserProfileDto?> GetUserProfileAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UpdateProfileDto dto);
    }
}
