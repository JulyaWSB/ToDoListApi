using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User
{
    public interface IUserRepository
    {
        Task<string> Create(Entities.User user);
        Task<bool> UserIsAlreadyRegistred(string email);
        Task<Entities.User> GetByEmail(string email);
        Task<Entities.User> Update(UpdateUserDto dto, string userId);
        Task<string> Delete(string userId);
    }
}
