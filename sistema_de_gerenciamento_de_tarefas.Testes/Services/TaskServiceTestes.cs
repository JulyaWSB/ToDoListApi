using Moq;
using FluentValidation;
using FluentValidation.Results;
using sistema_de_gerenciamento_de_tarefas.Aplication.Services;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;

public class TaskServiceTestes
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IValidator<CreateTaskDto>> _createValidatorMock = new();
    private readonly Mock<IValidator<UpdateTaskDto>> _updateValidatorMock = new();

    private readonly TaskService _taskService;

    public TaskServiceTestes()
    {
        _taskService = new TaskService(
            _taskRepositoryMock.Object,
            _userRepositoryMock.Object,
            _createValidatorMock.Object,
            _updateValidatorMock.Object
        );
    }

    #region CreateAsync

    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_DeveRetornarSucesso_QuandoDadosForemValidos()
    {
        CreateTaskDto createDto = new()
        {
            Title = "Nova Tarefa",
            Description = "Descrição",
            ExpiredAt = DateTime.UtcNow.AddDays(1),
            Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Pending,
            Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.Medium
        };

        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuarioteste@gmail.com",
            Name = "Usuário teste"
        };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.Create(createDto, user.Id))
            .ReturnsAsync(1);

        var resultado = await _taskService.CreateAsync(createDto, user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(1, resultado.Data);
        Assert.Equal("Tarefa criada com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_DeveRetornarFalha_QuandoValidacaoFalhar()
    {
        var createDto = new CreateTaskDto { Title = "", Description = "" };

        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Title", "Título é obrigatório."),
            new ValidationFailure("Description", "Descrição é obrigatória.")
        };

        var validationResult = new ValidationResult(validationFailures);

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(validationResult);

        var resultado = await _taskService.CreateAsync(createDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Título é obrigatório.", resultado.Message);
        Assert.Contains("Descrição é obrigatória.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        var createDto = new CreateTaskDto { Title = "Teste", Description = "Teste" };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _taskService.CreateAsync(createDto, "usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        var createDto = new CreateTaskDto { Title = "Teste", Description = "Teste" };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _taskService.CreateAsync(createDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao criar a tarefa", resultado.Message);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarSucesso_QuandoDadosForemValidos()
    {
        UpdateTaskDto updateDto = new()
        {
            Id = 1,
            Title = "Tarefa Atualizada",
            Description = "Descrição Atualizada",
            ExpiredAt = DateTime.UtcNow.AddDays(2),
            Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Completed,
            Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.High
        };

        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com",
            Name = "Usuário de Teste"
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.Update(updateDto, user.Id))
            .ReturnsAsync(updateDto.Id);

        var resultado = await _taskService.UpdateAsync(updateDto, user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(updateDto.Id, resultado.Data);
        Assert.Equal("Tarefa atualizada com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoValidacaoFalhar()
    {
        var updateDto = new UpdateTaskDto { Id = 1, Title = "", Description = "" };

        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Title", "Título é obrigatório."),
            new ValidationFailure("Description", "Descrição é obrigatória.")
        };

        var validationResult = new ValidationResult(validationFailures);

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(validationResult);

        var resultado = await _taskService.UpdateAsync(updateDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Título é obrigatório.", resultado.Message);
        Assert.Contains("Descrição é obrigatória.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        var updateDto = new UpdateTaskDto { Id = 1, Title = "Teste", Description = "Teste" };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _taskService.UpdateAsync(updateDto, "usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        var updateDto = new UpdateTaskDto { Id = 1, Title = "Teste", Description = "Teste" };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _taskService.UpdateAsync(updateDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao atualizar a tarefa", resultado.Message);
    }

    #endregion

    #region GetElementByIdAsync

    [Fact]
    public async System.Threading.Tasks.Task GetElementByIdAsync_DeveRetornarSucesso_QuandoTarefaPertencerAoUsuario()
    {
        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com",
            Name = "Usuário de Teste"
        };

        var task = new sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task
        {
            Id = 1,
            Title = "Minha tarefa",
            Description = "Descrição",
            ExpiredAt = DateTime.UtcNow.AddDays(3),
            Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Pending,
            Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.Medium,
            UserId = user.Id
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetElementById(task.Id))
            .ReturnsAsync(task);

        var resultado = await _taskService.GetElementByIdAsync(task.Id, user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(task, resultado.Data);
        Assert.Equal("Tarefa encontrada com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetElementByIdAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        int taskId = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _taskService.GetElementByIdAsync(taskId, "usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetElementByIdAsync_DeveRetornarFalha_QuandoTarefaNaoPertencerAoUsuario()
    {
        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com"
        };

        var task = new sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task
        {
            Id = 1,
            UserId = Guid.NewGuid().ToString()
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetElementById(task.Id))
            .ReturnsAsync(task);

        var resultado = await _taskService.GetElementByIdAsync(task.Id, user.Email);

        Assert.False(resultado.Success);
        Assert.Equal("Tarefa não pertence ao usuário.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetElementByIdAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        int taskId = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _taskService.GetElementByIdAsync(taskId, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao buscar a tarefa", resultado.Message);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarSucesso_QuandoTarefaPertencerAoUsuario()
    {
        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com",
            Name = "Usuário de Teste"
        };

        sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task task = new()
        {
            Id = 1,
            Title = "Tarefa a ser deletada",
            Description = "Descrição",
            ExpiredAt = DateTime.UtcNow.AddDays(1),
            Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Pending,
            Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.Low,
            UserId = user.Id
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetElementById(task.Id))
            .ReturnsAsync(task);

        _taskRepositoryMock
            .Setup(r => r.Delete(task.Id))
            .ReturnsAsync(task.Id);

        var resultado = await _taskService.DeleteAsync(task.Id, user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(task.Id, resultado.Data);
        Assert.Equal("Tarefa deletada com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        int taskId = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _taskService.DeleteAsync(taskId, "usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoTarefaNaoForEncontrada()
    {
        int taskId = 1;

        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetElementById(taskId))
            .ReturnsAsync((sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task)null);

        var resultado = await _taskService.DeleteAsync(taskId, user.Email);

        Assert.False(resultado.Success);
        Assert.Equal("Tarefa não encontrada.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoTarefaNaoPertencerAoUsuario()
    {
        int taskId = 1;

        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com"
        };

        sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task task = new()
        {
            Id = taskId,
            UserId = Guid.NewGuid().ToString()
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetElementById(taskId))
            .ReturnsAsync(task);

        var resultado = await _taskService.DeleteAsync(taskId, user.Email);

        Assert.False(resultado.Success);
        Assert.Equal("Tarefa não pertence ao usuário.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        int taskId = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _taskService.DeleteAsync(taskId, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao deletar a tarefa", resultado.Message);
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async System.Threading.Tasks.Task GetAllAsync_DeveRetornarSucesso_QuandoUsuarioExistir()
    {
        User user = new()
        {
            Id = Guid.NewGuid().ToString(),
            Email = "usuario@email.com",
            Name = "Usuário de Teste"
        };

        int pageSize = 10;
        int currentPage = 1;
        int totalPages = 1;

        var taskList = new List<sistema_de_gerenciamento_de_tarefas.Domain.Entities.Task>
        {
            new()
            {
                Id = 1,
                Title = "Tarefa 1",
                Description = "Descrição 1",
                ExpiredAt = DateTime.UtcNow.AddDays(1),
                Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Pending,
                Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.Medium,
                UserId = user.Id
            },
            new()
            {
                Id = 2,
                Title = "Tarefa 2",
                Description = "Descrição 2",
                ExpiredAt = DateTime.UtcNow.AddDays(2),
                Status = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskStatus.Completed,
                Priority = sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task.TaskPriority.High,
                UserId = user.Id
            }
        };

        TaskListResponseDto responseDto = new()
        {
            PageData = new sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.PaginateResponseDto
            {
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalCount = 2,
                TotalPages = totalPages,
            },
            Tasks = taskList
        };

        FilterTaskDto filterTaskDto = new();

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _taskRepositoryMock
            .Setup(r => r.GetAll(pageSize, currentPage, user.Id, filterTaskDto))
            .ReturnsAsync(responseDto);

        var resultado = await _taskService.GetAllAsync(pageSize, currentPage, user.Email, filterTaskDto);

        Assert.True(resultado.Success);
        Assert.Equal(responseDto, resultado.Data);
        Assert.Equal("Sucesso", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetAllAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        int pageSize = 10;
        int currentPage = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        FilterTaskDto filterTaskDto = new();

        var resultado = await _taskService.GetAllAsync(pageSize, currentPage, "usuario_invalido@email.com", filterTaskDto);

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetAllAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        int pageSize = 10;
        int currentPage = 1;

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        FilterTaskDto filterTaskDto = new();

        var resultado = await _taskService.GetAllAsync(pageSize, currentPage, "usuario@email.com", filterTaskDto);

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao pegar tarefas", resultado.Message);
    }

    #endregion
}
