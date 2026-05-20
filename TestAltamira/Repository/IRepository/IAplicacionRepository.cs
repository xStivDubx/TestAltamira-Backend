using TestAltamira.Models;

namespace TestAltamira.Repository.IRepository
{
    public interface IAplicacionRepository
    {
        ICollection<Aplicacion> GetAll();
        Aplicacion? GetById(int id);

        bool existsById(int id);
        bool existsByNombre(string nombre,int? idExcluir = null);
        bool Create(Aplicacion aplicacion);
        bool Update(Aplicacion aplicacion);
        bool Delete(Aplicacion aplicacion);
        bool Save();
    }
}
