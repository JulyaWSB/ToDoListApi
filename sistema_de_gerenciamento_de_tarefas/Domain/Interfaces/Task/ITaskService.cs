using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task
{
    public interface ITaskService
    {
        Task<ServiceResult<int>> CreateAsync(CreateTaskDto taskDto);
        Task<ServiceResult<Entities.Task>> GetElementById(int id);
        Task<ServiceResult<int>> UpdateAsync(UpdateTaskDto taskDto);
    }
}
