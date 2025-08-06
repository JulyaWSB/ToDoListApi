using sistema_de_gerenciamento_de_tarefas.Domain.Enums.Task;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task
{
    public class FilterTaskDto
    {
        public string? Title { get; set; } 
        public TaskPriority? Priority { get; set; } 
        public Domain.Enums.Task.TaskStatus? Status { get; set; } 
    }
}
