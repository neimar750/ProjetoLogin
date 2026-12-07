using ProjetoLogim.Models;

namespace ProjetoLogim.REPOSITORIOS
{
    public interface IUsuarioRepositorio
    {
        UsuarioModel? Autenticar(string email, string senha);
        bool Cadastrar(UsuarioModel usuario);
    }
}