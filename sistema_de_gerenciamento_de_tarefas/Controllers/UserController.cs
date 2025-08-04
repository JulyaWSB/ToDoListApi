using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Aplication.Helpers;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.User;

namespace sistema_de_gerenciamento_de_tarefas.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Created(string.Empty, result.Data);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _userService.LoginAsync(loginDto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(result.Data);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUserDto dto)
        {
            try
            {
                var email = User.GetEmail();

                var result = await _userService.UpdateAsync(dto, email);

                if (!result.Success)
                    return BadRequest(new { message = result.Message });

                return Ok(result.Data);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUser()
        {
            try
            {
                var email = User.GetEmail();

                var result = await _userService.GetUserAsync(email);

                if (!result.Success)
                    return BadRequest(new { message = result.Message });

                return Ok(result.Data);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            try
            {
                var email = User.GetEmail();

                if (string.IsNullOrEmpty(email))
                    return BadRequest(new { message = "Email não encontrado nos claims." });

                var result = await _userService.DeleteAsync(email);

                if (!result.Success)
                    return BadRequest(new { message = result.Message });

                return Ok(new { message = result.Data });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
