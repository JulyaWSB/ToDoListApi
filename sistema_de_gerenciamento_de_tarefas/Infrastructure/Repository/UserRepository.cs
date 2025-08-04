using Dapper;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;

namespace sistema_de_gerenciamento_de_tarefas.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        private const string userNotFoundMessage = "Usuário não encontrado.";
        private const string errorGetUserByEmailMessage = "Erro ao buscar o usuário por email.";

        public async Task<string> Create(User user)
        {

            try
            {
                var query = @"
                    INSERT INTO auth.users (id, name, lastName, email, password)
                    VALUES (@Id, @Name, @LastName, @Email, @Password)
                    RETURNING id;
                    ";

                var parameters = new
                {
                    user.Id,
                    user.Name,
                    user.LastName,
                    user.Email,
                    user.Password
                };

                using var connection = _context.CreateConnection();
                var newId = await connection.ExecuteScalarAsync<string>(query, parameters);

                if (newId == null)
                    throw new Exception("Erro ao retornar o Id do novo usuário criado.");

                return newId;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao inserir a usuário no banco de dados."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<bool> UserIsAlreadyRegistred(string email)
        {
            try
            {
                var query = "SELECT * FROM auth.users WHERE Email = @Email";
                using var connection = _context.CreateConnection();
                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Email = email });

                if (user == null)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? errorGetUserByEmailMessage
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<User> GetByEmail(string email)
        {
            try
            {
                var query = "SELECT * FROM auth.users WHERE Email = @Email";

                using var connection = _context.CreateConnection();
                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Email = email });

                if (user == null)
                    throw new Exception(userNotFoundMessage);

                return user;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? errorGetUserByEmailMessage
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }

        }

        public async Task<User> Update(UpdateUserDto dto, string userId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var queryFindFirst = @"SELECT * FROM auth.users WHERE id = @Id";
                var user = await connection.QueryFirstOrDefaultAsync<User>(queryFindFirst, new { Id = userId });

                if (user == null)
                    throw new KeyNotFoundException(userNotFoundMessage);

                var updateQuery = @"
                    UPDATE auth.users
                    SET name = @Name, lastName = @LastName
                    WHERE id = @Id;

                    SELECT * FROM auth.users WHERE id = @Id;
                    ";

                var parameters = new
                {
                    Id = userId,
                    dto.Name,
                    dto.LastName
                };

                using var multi = await connection.QueryMultipleAsync(updateQuery, parameters);
                var updatedUser = await multi.ReadFirstOrDefaultAsync<User>();

                if (updatedUser == null)
                    throw new Exception("Erro ao recuperar o usuário atualizado.");

                return updatedUser;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao atualizar o usuário no banco de dados."
                    : ex.Message;

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<string> Delete(string userId)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var query = "DELETE FROM auth.users WHERE id = @Id RETURNING id;";

                var parameters = new { Id = userId };
                var deletedUserId = await connection.ExecuteScalarAsync<string>(query, parameters);

                if (string.IsNullOrEmpty(deletedUserId))
                    throw new Exception("Erro ao retornar o Id do usuário deletado.");

                return deletedUserId;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao excluir o usuário."
                    : ex.Message;

                throw new Exception(errorMessage, ex);
            }
        }

    }
}
