using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User.Validators;
using sistema_de_gerenciamento_de_tarefas.Aplication.Responses;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ITaskRepository _taskRepository;
        private readonly IValidator<CreateUserDto> _createUserValidator;
        private readonly IValidator<UpdateUserDto> _updateUserValidator;
        private readonly IValidator<LoginDto> _loginValidator;

        public UserService(IUserRepository userRepository,
            IMapper mapper,
            IConfiguration configuration, 
            ITaskRepository taskRepository,
            IValidator<CreateUserDto> createUserDtoValidator,
            IValidator<UpdateUserDto> updateUserValidator,
            IValidator<LoginDto> loginValidator)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _taskRepository = taskRepository;
            _createUserValidator = createUserDtoValidator;
            _updateUserValidator = updateUserValidator;
            _loginValidator = loginValidator;
        }

        private const string userNotFoundMessage = "Usuário não encontrado.";
        private const string validationErrorMessage = "Erro de validação: ";

        public async Task<ServiceResult<string>> CreateUserAsync(CreateUserDto dto)
        {
            try
            {
                ValidationResult validationResult = await _createUserValidator.ValidateAsync(dto);

                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors
                        .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

                    return ServiceResult<string>.Fail(validationErrorMessage + string.Join(" | ", erros));
                }

                if (await _userRepository.UserIsAlreadyRegistred(dto.Email))
                    return ServiceResult<string>.Fail("Esse Email já está cadastrado");

                User user = new()
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = dto.Name,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
                };
                string userId = await _userRepository.Create(user);

                return ServiceResult<string>.Ok(userId, "Usuário criado com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<string>.Fail($"Erro ao criar o usuário: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LoginResponseDto>> LoginAsync([FromBody] LoginDto loginDto)
        {
            try
            {
                ValidationResult validationResult = await _loginValidator.ValidateAsync(loginDto);

                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors
                        .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

                    return ServiceResult<LoginResponseDto>.Fail(validationErrorMessage + string.Join(" | ", erros));
                }

                User user = await _userRepository.GetByEmail(loginDto.Email);

                if (user == null)
                    return ServiceResult<LoginResponseDto>.Fail(userNotFoundMessage);

                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
                    return ServiceResult<LoginResponseDto>.Fail("Usuário incorreto.");

                var loginResponse = new LoginResponseDto
                {
                    User = _mapper.Map<UserDto>(user), 
                    Token = GenerateJwtToken(user.Email)
                };

                return ServiceResult<LoginResponseDto>.Ok(loginResponse, "Usuário logado com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<LoginResponseDto>.Fail($"Erro ao realizar o login: {ex.Message}");
            }

        }
        public async Task<ServiceResult<UserDto>> UpdateAsync(UpdateUserDto dto, string email)
        {
            try
            {
                ValidationResult validationResult = await _updateUserValidator.ValidateAsync(dto);

                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors
                        .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

                    return ServiceResult<UserDto>.Fail(validationErrorMessage + string.Join(" | ", erros));
                }

                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<UserDto>.Fail(userNotFoundMessage);

                var updatedUser = await _userRepository.Update(dto, user.Id);

                return ServiceResult<UserDto>.Ok(_mapper.Map<UserDto>(updatedUser), "Usuário atualizado com sucesso");
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Fail($"Erro ao editar usuário: {ex.Message}");
            }
        }

        public async Task<ServiceResult<UserDto>> GetUserAsync(string email)
        {
            try
            {
                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<UserDto>.Fail(userNotFoundMessage);

                return ServiceResult<UserDto>.Ok(_mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Fail($"Erro ao buscar usuário: {ex.Message}");
            }
        }

        public async Task<ServiceResult<string>> DeleteAsync(string email)
        {
            try
            {
                User user = await _userRepository.GetByEmail(email);

                if (user == null)
                    return ServiceResult<string>.Fail(userNotFoundMessage);

                await _userRepository.Delete(user.Id);
                await _taskRepository.DeleteAllByUserId(user.Id);

                return ServiceResult<string>.Ok(user.Id, "Usuário deletado com sucesso.");
            }
            catch (Exception ex)
            {
                return ServiceResult<string>.Fail($"Erro ao deletar usuário: {ex.Message}");
            }
        }

        private string GenerateJwtToken(string email)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Email, email)
            }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
