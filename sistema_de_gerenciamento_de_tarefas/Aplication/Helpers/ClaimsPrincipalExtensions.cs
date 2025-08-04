using System.Security.Claims;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetEmail(this ClaimsPrincipal user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user), "Usuário não está autenticado.");

            var email = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
                throw new UnauthorizedAccessException("Email não encontrado nos claims do usuário.");

            return email;
        }
    }
}
