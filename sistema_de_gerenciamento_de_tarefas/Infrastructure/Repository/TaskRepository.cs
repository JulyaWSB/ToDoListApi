using Dapper;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using System.Text;

namespace sistema_de_gerenciamento_de_tarefas.Infrastructure.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DapperContext _context;

        public TaskRepository(DapperContext context)
        {
            _context = context;
        }

        private const string taskNotBelongUserMessage = "A tarefa não pertence ao usuário atual.";
        private const string taskNotFoundMessage = "A tarefa não foi encontrada.";

        public async Task<int> Create(CreateTaskDto task, string userId)
        {
            try
            {
                var query = @"
                    INSERT INTO task.tasks (title, description, expiredAt, status, priority, userId)
                    VALUES (@Title, @Description, @ExpiredAt, @Status, @Priority, @UserId)
                    RETURNING id;
                    ";

                var parameters = new
                {
                    task.Title,
                    task.Description,
                    task.ExpiredAt,
                    Status = task.Status.ToString(),
                    Priority = task.Priority.ToString(),
                    userId
                };

                using var connection = _context.CreateConnection();
                var newId = await connection.ExecuteScalarAsync<int>(query, parameters);

                return newId;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao inserir a tarefa no banco de dados."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<Domain.Entities.Task> GetElementById(int id)
        {
            try
            {
                var query = @"SELECT * FROM task.tasks WHERE id = @Id;";

                using var connection = _context.CreateConnection();
                var task = await connection.QueryFirstOrDefaultAsync<Domain.Entities.Task>(query, new { Id = id });

                if (task == null)
                    throw new KeyNotFoundException(taskNotFoundMessage);

                return task;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao buscar a tarefa pelo ID."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<int> Update(UpdateTaskDto task, string userId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var queryFindFirst = @"SELECT * FROM task.tasks WHERE id = @Id";

                var savedTask = await connection.QueryFirstOrDefaultAsync<Domain.Entities.Task>(queryFindFirst, new { task.Id });

                if (savedTask == null)
                    throw new KeyNotFoundException(taskNotFoundMessage);

                if (savedTask.UserId != userId)
                    throw new UnauthorizedAccessException(taskNotBelongUserMessage);

                var query = @"
                UPDATE task.tasks
                SET title = @Title, description = @Description, expiredAt = @ExpiredAt, status = @Status, priority = @Priority
                WHERE id = @Id;
                ";

                var parameters = new
                {
                    task.Id,
                    task.Title,
                    task.Description,
                    task.ExpiredAt,
                    Status = task.Status.ToString(),
                    Priority = task.Priority.ToString(),
                };

                await connection.ExecuteAsync(query, parameters);

                return task.Id;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao atualizar a tarefa no banco de dados."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                var query = @"DELETE FROM task.tasks WHERE id = @Id;";
                using var connection = _context.CreateConnection();

                await connection.ExecuteAsync(query, new { Id = id });

                return id;
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao deletar a tarefa no banco de dados."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<TaskListResponseDto> GetAll(int pageSize, int currentPage, string userId, FilterTaskDto filter)
        {
            try
            {
                var offset = (currentPage - 1) * pageSize;

                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("SELECT * FROM task.tasks WHERE userId = @UserId");

                var parameters = new DynamicParameters();
                parameters.Add("UserId", userId);
                parameters.Add("Offset", offset);
                parameters.Add("PageSize", pageSize);

                if (filter != null)
                {
                    if (!string.IsNullOrWhiteSpace(filter.Title))
                    {
                        sqlBuilder.AppendLine("AND title ILIKE @Title");
                        parameters.Add("Title", $"%{filter.Title}%");
                    }

                    if (filter.Priority != null)
                    {
                        sqlBuilder.AppendLine("AND priority = @Priority");
                        parameters.Add("Priority", filter.Priority.ToString());
                    }

                    if (filter.Status != null)
                    {
                        sqlBuilder.AppendLine("AND status = @Status");
                        parameters.Add("Status", filter.Status.ToString());
                    }
                }

                sqlBuilder.AppendLine("ORDER BY expiredAt");
                sqlBuilder.AppendLine("OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;");

                var countBuilder = new StringBuilder();
                countBuilder.AppendLine("SELECT COUNT(*) FROM task.tasks WHERE userId = @UserId");

                if (filter != null)
                {
                    if (!string.IsNullOrWhiteSpace(filter.Title))
                    {
                        countBuilder.AppendLine("AND title ILIKE @Title");
                    }

                    if (filter.Priority != null)
                    {
                        countBuilder.AppendLine("AND priority = @Priority");
                    }

                    if (filter.Status != null)
                    {
                        countBuilder.AppendLine("AND status = @Status");
                    }
                }

                var finalQuery = sqlBuilder.ToString() + "\n" + countBuilder.ToString();

                using var connection = _context.CreateConnection();
                using var multi = await connection.QueryMultipleAsync(finalQuery, parameters);

                var tasks = (await multi.ReadAsync<Domain.Entities.Task>()).ToList();
                var totalCount = await multi.ReadFirstAsync<int>();

                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                return new TaskListResponseDto
                {
                    Tasks = tasks,
                    PageData = new PaginateResponseDto
                    {
                        TotalCount = totalCount,
                        PageSize = pageSize,
                        CurrentPage = currentPage,
                        TotalPages = totalPages
                    }
                };
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao buscar tarefas paginadas pelo userId."
                    : $"{ex.Message}";

                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<int> DeleteAllByUserId(string userId)
        {
            try
            {
                var query = @"DELETE FROM task.tasks WHERE userId = @UserId;";

                using var connection = _context.CreateConnection();

                var affectedRows = await connection.ExecuteAsync(query, new { UserId = userId });

                return affectedRows; 
            }
            catch (Exception ex)
            {
                string errorMessage = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Erro ao deletar as tarefas do usuário no banco de dados."
                    : ex.Message;

                throw new Exception(errorMessage, ex);
            }
        }
    }
}
