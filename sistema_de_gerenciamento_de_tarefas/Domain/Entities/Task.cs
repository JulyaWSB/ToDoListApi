namespace sistema_de_gerenciamento_de_tarefas.Domain.Entities
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; } 
        public DateTime ExpiredAt { get; set; }  
        public Enums.Task.TaskStatus Status { get; set; }
        public Enums.Task.TaskPriority Priority { get; set; }
        public string UserId { get; set; }

    }
}
