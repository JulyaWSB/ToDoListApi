using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User
{
    public interface IUserService
    {
        Task<ServiceResult<string>> CreateUserAsync(CreateUserDto dto);
        Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<ServiceResult<UserDto>> UpdateAsync(UpdateUserDto dto, string email);
        Task<ServiceResult<UserDto>> GetUserAsync(string email);
        Task<ServiceResult<string>> DeleteAsync(string email);
    }
}
