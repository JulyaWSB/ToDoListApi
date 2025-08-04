namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User
{
    public class LoginResponseDto
    {
        public UserDto User { get; set; }
        public string Token { get; set; }
    }
}
