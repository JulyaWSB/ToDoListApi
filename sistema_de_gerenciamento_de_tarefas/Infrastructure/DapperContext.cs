using System.Data;
using Npgsql;

namespace sistema_de_gerenciamento_de_tarefas.Infrastructure
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection()
        => new NpgsqlConnection(_connectionString);
    }
}
