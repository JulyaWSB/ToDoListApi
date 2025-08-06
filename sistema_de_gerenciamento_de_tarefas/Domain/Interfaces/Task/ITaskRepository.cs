using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task
{
    public interface ITaskRepository
    {
        Task<int> Create(CreateTaskDto task, string userId);
        Task<Entities.Task> GetElementById(int id);
        Task<int> Update(UpdateTaskDto task, string userId);
        Task<int> Delete(int id);
        Task<TaskListResponseDto> GetAll(int pageSize, int currentPage, string userId, FilterTaskDto filter);
        Task<int> DeleteAllByUserId(string userId);
    }
}
