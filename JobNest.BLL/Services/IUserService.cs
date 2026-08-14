using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;

namespace JobNest.BLL.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(CreateUserDto dto);
        Task<bool> DeleteUserAsync(int id);
    }
}
