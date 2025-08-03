using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<ServiceResult<int>> CreateAsync(CreateTaskDto taskDto)
        {
            {
                try
                {
                    if (taskDto == null)
                        return ServiceResult<int>.Fail("Dados da tarefa inválidos.");

                    int createdTaskId = await _taskRepository.CreateAsync(taskDto);

                    return ServiceResult<int>.Ok(createdTaskId, "Tarefa criada com sucesso.");
                }
                catch (Exception ex)
                {
                    return ServiceResult<int>.Fail($"Erro ao criar a tarefa: {ex.Message}");
                }
            }
        }

        public async Task<ServiceResult<Domain.Entities.Task>> GetElementById(int id)
        {
            try
            {
                var task = await _taskRepository.GetElementById(id);
               
                return ServiceResult<Domain.Entities.Task>.Ok(task, "Tarefa encontrada com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<Domain.Entities.Task>.Fail($"Erro ao buscar a tarefa: {ex.Message}");
            }
        }

        public async Task<ServiceResult<int>> UpdateAsync(UpdateTaskDto taskDto)
        {
            try
            {
                if (taskDto == null)
                    return ServiceResult<int>.Fail("Dados da tarefa inválidos.");

                int updatedTaskId = await _taskRepository.UpdateAsync(taskDto);
                return ServiceResult<int>.Ok(updatedTaskId, "Tarefa atualizada com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<int>.Fail($"Erro ao atualizar a tarefa: {ex.Message}");
            }
        }
    }
}