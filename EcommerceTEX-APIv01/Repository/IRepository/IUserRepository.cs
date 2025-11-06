using System.Collections.Generic;
using System.Threading.Tasks;
using EcommerceTEX_APIv01.DTOs;
using EcommerceTEX_APIv01.Models.Dtos;

namespace EcommerceTEX_APIv01.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserReadDTO>> GetAllUsersAsync();
        Task<UserReadDTO> GetUserByIdAsync(int id);
        Task<int> CreateUserAsync(UserCreateDTO userDto);
        Task<bool> UpdateUserAsync(int id, UserUpdateDTO userDto);
        Task<bool> SoftDeleteUserAsync(int id);
        Task<UserLoginResponseDTO> LoginUserAsync(UserLoginDTO loginDto);
    }
}
