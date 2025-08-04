namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs
{
    public class PaginateResponseDto
    {
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 10;
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
    }
}
