namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task
{
    public class CreateTaskDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ExpiredAt { get; set; }
        public Domain.Enums.Task.TaskStatus Status { get; set; }
        public Domain.Enums.Task.TaskPriority Priority { get; set; }

    }
}
