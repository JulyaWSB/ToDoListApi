namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task
{
    public class TaskListResponseDto
    {
        public List<Domain.Entities.Task> Tasks { get; set; } 
        public PaginateResponseDto PageData { get; set; }
    }
}
