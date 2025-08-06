using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Moq;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Aplication.Services;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IConfiguration> _configurationMock = new();
    private readonly Mock<ITaskRepository> _taskRepositoryMock = new();
    private readonly Mock<IValidator<CreateUserDto>> _createValidatorMock = new();
    private readonly Mock<IValidator<UpdateUserDto>> _updateValidatorMock = new();
    private readonly Mock<IValidator<LoginDto>> _loginValidatorMock = new();

    private readonly UserService _userService;

    public UserServiceTests()
    {
        _configurationMock.Setup(c => c["Jwt:Key"]).Returns("esta-chave-deve-ter-pelo-menos-32-caracteres!");

        _userService = new UserService(
            _userRepositoryMock.Object,
            _mapperMock.Object,
            _configurationMock.Object,
            _taskRepositoryMock.Object,
            _createValidatorMock.Object,
            _updateValidatorMock.Object,
            _loginValidatorMock.Object
        );
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateUserAsync_DeveRetornarSucesso_QuandoDadosForemValidos()
    {
        CreateUserDto createDto = new()
        {
            Name = "Nome",
            LastName = "Sobrenome",
            Email = "teste@email.com",
            Password = "Senha123"
        };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.UserIsAlreadyRegistred(createDto.Email))
            .ReturnsAsync(false);

        _userRepositoryMock
            .Setup(r => r.Create(It.IsAny<User>()))
            .ReturnsAsync("id-gerado");

        var resultado = await _userService.CreateUserAsync(createDto);

        Assert.True(resultado.Success);
        Assert.Equal("id-gerado", resultado.Data);
        Assert.Equal("Usuário criado com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateUserAsync_DeveRetornarFalha_QuandoValidacaoFalhar()
    {
        CreateUserDto createDto = new() { Name = "", LastName = "", Email = "", Password = "" };

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "Nome é obrigatório."),
            new ValidationFailure("Email", "Email inválido.")
        };

        var validationResult = new ValidationResult(failures);

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(validationResult);

        var resultado = await _userService.CreateUserAsync(createDto);

        Assert.False(resultado.Success);
        Assert.Contains("Nome é obrigatório.", resultado.Message);
        Assert.Contains("Email inválido.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateUserAsync_DeveRetornarFalha_QuandoEmailJaEstiverCadastrado()
    {
        CreateUserDto createDto = new()
        {
            Name = "Nome",
            LastName = "Sobrenome",
            Email = "teste@email.com",
            Password = "Senha123"
        };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.UserIsAlreadyRegistred(createDto.Email))
            .ReturnsAsync(true);

        var resultado = await _userService.CreateUserAsync(createDto);

        Assert.False(resultado.Success);
        Assert.Equal("Esse Email já está cadastrado", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateUserAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        CreateUserDto createDto = new()
        {
            Name = "Nome",
            LastName = "Sobrenome",
            Email = "teste@email.com",
            Password = "Senha123"
        };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(createDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.UserIsAlreadyRegistred(createDto.Email))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _userService.CreateUserAsync(createDto);

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao criar o usuário", resultado.Message);
    }
    [Fact]
    public async System.Threading.Tasks.Task LoginAsync_DeveRetornarSucesso_QuandoCredenciaisForemValidas()
    {
        LoginDto loginDto = new()
        {
            Email = "usuario@email.com",
            Password = "Senha123"
        };

        User user = new()
        {
            Id = "id-usuario",
            Email = loginDto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(loginDto.Password),
            Name = "Nome",
            LastName = "Sobrenome"
        };

        UserDto userDto = new()
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            LastName = user.LastName
        };

        LoginResponseDto loginResponseDto = new()
        {
            User = userDto,
            Token = "token-gerado"
        };

        _loginValidatorMock
            .Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(loginDto.Email))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        // Como o token é gerado internamente, só vamos checar se ele não está null ou vazio depois
        var resultado = await _userService.LoginAsync(loginDto);

        Assert.True(resultado.Success);
        Assert.NotNull(resultado.Data);
        Assert.Equal(userDto.Email, resultado.Data.User.Email);
        Assert.False(string.IsNullOrWhiteSpace(resultado.Data.Token));
        Assert.Equal("Usuário logado com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task LoginAsync_DeveRetornarFalha_QuandoValidacaoFalhar()
    {
        LoginDto loginDto = new()  { Email = "", Password = "" };

        var failures = new List<ValidationFailure>
    {
        new ValidationFailure("Email", "Email é obrigatório."),
        new ValidationFailure("Password", "Senha é obrigatória.")
    };

        var validationResult = new ValidationResult(failures);

        _loginValidatorMock
            .Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(validationResult);

        var resultado = await _userService.LoginAsync(loginDto);

        Assert.False(resultado.Success);
        Assert.Contains("Email: Email é obrigatório.", resultado.Message);
        Assert.Contains("Password: Senha é obrigatória.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task LoginAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        LoginDto loginDto = new()
        {
            Email = "invalido@email.com",
            Password = "Senha123"
        };

        _loginValidatorMock
            .Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(loginDto.Email))
            .ReturnsAsync((User)null);

        var resultado = await _userService.LoginAsync(loginDto);

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task LoginAsync_DeveRetornarFalha_QuandoSenhaIncorreta()
    {
        LoginDto loginDto = new()
        {
            Email = "usuario@email.com",
            Password = "SenhaErrada"
        };

        var user = new User
        {
            Id = "id-usuario",
            Email = loginDto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword("SenhaCorreta")
        };

        _loginValidatorMock
            .Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(loginDto.Email))
            .ReturnsAsync(user);

        var resultado = await _userService.LoginAsync(loginDto);

        Assert.False(resultado.Success);
        Assert.Equal("Usuário incorreto.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task LoginAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        LoginDto loginDto = new()
        {
            Email = "usuario@email.com",
            Password = "Senha123"
        };

        _loginValidatorMock
            .Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(loginDto.Email))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _userService.LoginAsync(loginDto);

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao realizar o login", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarSucesso_QuandoDadosValidosForemFornecidos()
    {
        UpdateUserDto updateDto = new()
        {
            Name = "Novo Nome",
            LastName = "Novo Sobrenome"
        };

        User user = new()
        {
            Id = "id-usuario",
            Email = "usuario@email.com",
            Name = "Nome Antigo",
            LastName = "Sobrenome Antigo"
        };

        User updatedUser = new()
        {
            Id = user.Id,
            Email = user.Email,
            Name = updateDto.Name,
            LastName = updateDto.LastName
        };

        UserDto updatedUserDto = new()
        {
            Id = updatedUser.Id,
            Email = updatedUser.Email,
            Name = updatedUser.Name,
            LastName = updatedUser.LastName
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(r => r.Update(updateDto, user.Id))
            .ReturnsAsync(updatedUser);

        _mapperMock
            .Setup(m => m.Map<UserDto>(updatedUser))
            .Returns(updatedUserDto);

        var resultado = await _userService.UpdateAsync(updateDto, user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(updatedUserDto.Id, resultado.Data.Id);
        Assert.Equal(updatedUserDto.Name, resultado.Data.Name);
        Assert.Equal(updatedUserDto.LastName, resultado.Data.LastName);
        Assert.Equal("Usuário atualizado com sucesso", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoValidacaoFalhar()
    {
        UpdateUserDto updateDto = new() { Name = "", LastName = "" };

        var failures = new List<ValidationFailure>
    {
        new ValidationFailure("Name", "Nome é obrigatório."),
        new ValidationFailure("LastName", "Sobrenome é obrigatório.")
    };

        var validationResult = new ValidationResult(failures);

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(validationResult);

        var resultado = await _userService.UpdateAsync(updateDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Name: Nome é obrigatório.", resultado.Message);
        Assert.Contains("LastName: Sobrenome é obrigatório.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        UpdateUserDto updateDto = new() { Name = "Nome", LastName = "Sobrenome" };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _userService.UpdateAsync(updateDto, "usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        UpdateUserDto updateDto = new()  { Name = "Nome", LastName = "Sobrenome" };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(updateDto, default))
            .ReturnsAsync(new ValidationResult());

        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _userService.UpdateAsync(updateDto, "usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao editar usuário", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetUserAsync_DeveRetornarSucesso_QuandoUsuarioExistir()
    {
        User user = new()
        {
            Id = "id-usuario",
            Name = "Nome Teste",
            LastName = "Sobrenome Teste",
            Email = "usuario@email.com"
        };

        var userDto = new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            LastName = user.LastName,
            Email = user.Email
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        var resultado = await _userService.GetUserAsync(user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(userDto.Id, resultado.Data.Id);
        Assert.Equal(userDto.Name, resultado.Data.Name);
        Assert.Equal(userDto.LastName, resultado.Data.LastName);
        Assert.Equal(userDto.Email, resultado.Data.Email);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetUserAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _userService.GetUserAsync("usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetUserAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _userService.GetUserAsync("usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao buscar usuário", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarSucesso_QuandoUsuarioExistir()
    {
        User user = new()
        {
            Id = "id-usuario",
            Email = "usuario@email.com",
            Name = "Nome",
            LastName = "Sobrenome"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmail(user.Email))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(r => r.Delete(user.Id))
            .ReturnsAsync(user.Id);  

        _taskRepositoryMock
            .Setup(r => r.DeleteAllByUserId(user.Id))
            .ReturnsAsync(1); 

        var resultado = await _userService.DeleteAsync(user.Email);

        Assert.True(resultado.Success);
        Assert.Equal(user.Id, resultado.Data);
        Assert.Equal("Usuário deletado com sucesso.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoUsuarioNaoForEncontrado()
    {
        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync((User)null);

        var resultado = await _userService.DeleteAsync("usuario_invalido@email.com");

        Assert.False(resultado.Success);
        Assert.Equal("Usuário não encontrado.", resultado.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteAsync_DeveRetornarFalha_QuandoExcecaoForLançada()
    {
        _userRepositoryMock
            .Setup(r => r.GetByEmail(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Erro inesperado"));

        var resultado = await _userService.DeleteAsync("usuario@email.com");

        Assert.False(resultado.Success);
        Assert.Contains("Erro ao deletar usuário", resultado.Message);
    }
}
