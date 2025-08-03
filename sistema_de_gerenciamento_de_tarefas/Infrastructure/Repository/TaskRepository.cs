using Dapper;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;

namespace sistema_de_gerenciamento_de_tarefas.Infrastructure.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DapperContext _context;

        public TaskRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<int> CreateAsync(CreateTaskDto task)
        {

            try
            {
                var query = @"
                INSERT INTO task.tasks (title, description, expired_at, status, priority)
                VALUES (@Title, @Description, @ExpiredAt, @Status, @Priority)
                RETURNING id;
            ";

                var parameters = new
                {
                    task.Title,
                    task.Description,
                    // formatar
                    task.ExpiredAt,
                    Status = task.Status.ToString(),
                    Priority = task.Priority.ToString()
                };

                using var connection = _context.CreateConnection();
                var newId = await connection.ExecuteScalarAsync<int>(query, parameters);

                return newId;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao inserir a tarefa no banco de dados.", ex);
            }
        }
    }
}
