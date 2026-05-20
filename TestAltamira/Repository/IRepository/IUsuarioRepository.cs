using TestAltamira.Models;

namespace TestAltamira.Repository.IRepository
{
    public interface IUsuarioRepository
    {
        ICollection<Usuario> GetAll();
        Usuario? GetById(int id);

        bool existsById(int id);
        bool existsByNombre(string nombre);
        bool Create(Usuario usuario);
        bool Update(Usuario usuario);
        bool Delete(Usuario usuario);
        bool Save();
    }
}
