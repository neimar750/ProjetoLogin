using Microsoft.Extensions.Configuration;
using MySqlConnector;
using ProjetoLogim.Models;

namespace ProjetoLogim.REPOSITORIOS
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");
        }
        public bool Cadastrar(UsuarioModel usuario)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            const string sql = @"
        INSERT INTO usuarios (Nome, Email, Senha)
        VALUES (@Nome, @Email, @Senha);";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Nome", usuario.Nome);
            command.Parameters.AddWithValue("@Email", usuario.Email);
            command.Parameters.AddWithValue("@Senha", usuario.Senha);

            return command.ExecuteNonQuery() > 0;
        }

        public UsuarioModel? Autenticar(string email, string senha)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            const string sql = @"
                SELECT Id, Nome, Email, Senha
                FROM usuarios
                WHERE Email = @Email AND Senha = @Senha
                LIMIT 1;";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Senha", senha);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new UsuarioModel
                {
                    Id = reader.GetInt32("Id"),
                    Nome = reader.GetString("Nome"),
                    Email = reader.GetString("Email"),
                    Senha = reader.GetString("Senha")
                };
            }

            return null;
        }
    }
}