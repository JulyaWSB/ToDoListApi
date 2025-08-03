using Microsoft.AspNetCore.Mvc;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;

namespace sistema_de_gerenciamento_de_tarefas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateTaskDto dto)
        {
            var result = await _taskService.CreateAsync(dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Created(string.Empty, result.Data);
        }

    }   

}
