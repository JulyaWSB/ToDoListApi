using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;

namespace sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task
{
    public interface ITaskRepository
    {
        Task<int> CreateAsync(CreateTaskDto task);
    }
}
