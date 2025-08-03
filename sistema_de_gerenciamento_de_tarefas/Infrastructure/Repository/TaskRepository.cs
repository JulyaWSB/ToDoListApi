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

        public async Task<Domain.Entities.Task> GetElementById(int id)
        {
            try
            {
                var query = @"
                SELECT id, title, description, expired_at, status, priority
                FROM task.tasks
                WHERE id = @Id;
            ";

                using var connection = _context.CreateConnection();
                var task = await connection.QueryFirstOrDefaultAsync<Domain.Entities.Task>(query, new { Id = id });

                if (task == null)
                    throw new Exception($"Tarefa com ID {id} não encontrada.");
                
                return task;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar a tarefa pelo ID.", ex);
            }
        }

        public async Task<int> UpdateAsync(UpdateTaskDto task)
        {
            try
            {
                var query = @"
                UPDATE task.tasks
                SET title = @Title, description = @Description, expired_at = @ExpiredAt, status = @Status, priority = @Priority
                WHERE id = @Id;
            ";
                var parameters = new
                {
                    task.Id,
                    task.Title,
                    task.Description,
                    task.ExpiredAt,
                    Status = task.Status.ToString(),
                    Priority = task.Priority.ToString()
                };

                using var connection = _context.CreateConnection();
                await connection.ExecuteAsync(query, parameters);

                return task.Id;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar a tarefa no banco de dados.", ex);
            }
        }
    }
}
