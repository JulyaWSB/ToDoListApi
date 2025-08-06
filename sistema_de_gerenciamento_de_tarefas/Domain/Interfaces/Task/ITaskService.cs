using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task
{
    public interface ITaskService
    {
        Task<ServiceResult<int>> CreateAsync(CreateTaskDto taskDto, string email);
        Task<ServiceResult<Entities.Task>> GetElementByIdAsync(int id, string email);
        Task<ServiceResult<int>> UpdateAsync(UpdateTaskDto taskDto, string email);
        Task<ServiceResult<int>> DeleteAsync(int id, string email);
        Task<ServiceResult<TaskListResponseDto>> GetAllAsync(int pageSize, int currentPage, string email, FilterTaskDto filterTaskDto);
    }
}
