using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;
using FluentValidation;
using FluentValidation.Results;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository;
        private readonly IValidator<CreateTaskDto> _createValidator;
        private readonly IValidator<UpdateTaskDto> _updateValidator;

        public TaskService(ITaskRepository taskRepository, 
            IUserRepository userRepository, 
            IValidator<CreateTaskDto> createValidator, 
            IValidator<UpdateTaskDto> updateValidator)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        private const string userNotFoundMessage = "Usuário não encontrado.";
        private const string taskNotBelongToUserMessage = "Tarefa não pertence ao usuário.";
        private const string validationErrorMessage = "Erro de validação: ";

        public async Task<ServiceResult<int>> CreateAsync(CreateTaskDto taskDto, string email)
        {
            {
                try
                {
                    ValidationResult validationResult = await _createValidator.ValidateAsync(taskDto);

                    if (!validationResult.IsValid)
                    {
                        var erros = validationResult.Errors
                            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

                        return ServiceResult<int>.Fail(validationErrorMessage + string.Join(" | ", erros));
                    }

                    User user = await _userRepository.GetByEmail(email);

                    if (user == null)
                        return ServiceResult<int>.Fail(userNotFoundMessage);

                    int createdTaskId = await _taskRepository.Create(taskDto, user.Id);

                    return ServiceResult<int>.Ok(createdTaskId, "Tarefa criada com sucesso.");
                }
                catch (Exception ex)
                {
                    return ServiceResult<int>.Fail($"Erro ao criar a tarefa: {ex.Message}");
                }
            }
        }

        public async Task<ServiceResult<Domain.Entities.Task>> GetElementByIdAsync(int id, string email)
        {
            try
            {
                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<Domain.Entities.Task>.Fail(userNotFoundMessage);

                var task = await _taskRepository.GetElementById(id);

                if (task.UserId != user.Id)
                    return ServiceResult<Domain.Entities.Task>.Fail(taskNotBelongToUserMessage);

                return ServiceResult<Domain.Entities.Task>.Ok(task, "Tarefa encontrada com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<Domain.Entities.Task>.Fail($"Erro ao buscar a tarefa: {ex.Message}");
            }
        }

        public async Task<ServiceResult<int>> UpdateAsync(UpdateTaskDto taskDto, string email)
        {
            try
            {
                ValidationResult validationResult = await _updateValidator.ValidateAsync(taskDto);

                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors
                        .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

                    return ServiceResult<int>.Fail(validationErrorMessage + string.Join(" | ", erros));
                }

                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<int>.Fail(userNotFoundMessage);

                int updatedTaskId = await _taskRepository.Update(taskDto, user.Id);
                return ServiceResult<int>.Ok(updatedTaskId, "Tarefa atualizada com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<int>.Fail($"Erro ao atualizar a tarefa: {ex.Message}");
            }
        }

        public async Task<ServiceResult<int>> DeleteAsync(int id, string email)
        {
            try
            {
                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<int>.Fail(userNotFoundMessage);

                var task = await _taskRepository.GetElementById(id);

                if (task == null)
                    return ServiceResult<int>.Fail("Tarefa não encontrada.");

                if (task.UserId != user.Id)
                    return ServiceResult<int>.Fail(taskNotBelongToUserMessage);

                int deletedTaskId = await _taskRepository.Delete(id);

                return ServiceResult<int>.Ok(deletedTaskId, "Tarefa deletada com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<int>.Fail($"Erro ao deletar a tarefa: {ex.Message}");
            }
        }

        public async Task<ServiceResult<TaskListResponseDto>> GetAllAsync(int pageSize, int currentPage, string email, FilterTaskDto filterTaskDto)
        {
            try
            {
                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<TaskListResponseDto>.Fail(userNotFoundMessage);

                var response = await _taskRepository.GetAll(pageSize, currentPage, user.Id, filterTaskDto);

                return ServiceResult<TaskListResponseDto>.Ok(response);
            }
            catch (Exception ex)
            {
                return ServiceResult<TaskListResponseDto>.Fail($"Erro ao pegar tarefas: {ex.Message}");
            }
        }
    }
}