using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Services
{
    public class TaskService : ITaskService
    {
        public async Task<Domain.Entities.Task> CreateAsync(CreateTaskDto taskDto)
        {
            await Task.Delay(100);
            var task = new Domain.Entities.Task
            {
                Id = 1,
                Title = taskDto.Title,
                Description = taskDto.Description,
                ExpiredAt = taskDto.ExpiredAt,
                Status = taskDto.Status
            };
            return task;
        }
    }
}
