using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Aplication.Helpers;
using sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;

namespace sistema_de_gerenciamento_de_tarefas.Controllers
{
    [ApiController]
    [Route("task")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            try
            {
                var email = User.GetEmail();

                var result = await _taskService.CreateAsync(dto, email);

                if (!result.Success)
                    return BadRequest(new { message = result.Message });

                return Created(string.Empty, result.Data);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var email = User.GetEmail();

                var result = await _taskService.GetElementByIdAsync(id, email);

                if (!result.Success)
                    return NotFound(new { message = result.Message });

                return Ok(result.Data);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateTaskDto dto)
        {
            try
            {
                var email = User.GetEmail();

                var result = await _taskService.UpdateAsync(dto, email);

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
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var email = User.GetEmail();

                var result = await _taskService.DeleteAsync(id, email);

                if (!result.Success)
                    return NotFound(new { message = result.Message });

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] int currentPage = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] string title = "",
            [FromQuery] TaskPriority? priority = null,
            [FromQuery] Domain.Enums.Task.TaskStatus? status = null)
        {
            try    
            {
                var email = User.GetEmail();

                FilterTaskDto filterTaskDto = new();

                if(title != null)   
                    filterTaskDto.Title = title;

                if(priority != null)
                    filterTaskDto.Priority = priority.Value;

                if(status!= null)
                    filterTaskDto.Status = status.Value;

                var result = await _taskService.GetAllAsync(pageSize, currentPage, email, filterTaskDto);

                if (!result.Success)
                    return NotFound(new { message = result.Message });

                return Ok(result.Data);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
