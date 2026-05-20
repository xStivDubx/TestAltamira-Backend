using TestAltamira.Data;
using TestAltamira.Models;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Repository
{
    public class AplicacionRepository : IAplicacionRepository
    {

        private readonly ApplicationDbContext _db;

        public AplicacionRepository(ApplicationDbContext db)
        {
            _db = db;
        }



        public bool Create(Aplicacion aplicacion)
        {
            aplicacion.FechaCreado = DateTime.Now;
            _db.Aplicaciones.Add(aplicacion);
            return Save();
        }

        public bool Delete(Aplicacion aplicacion)
        {
            _db.Aplicaciones.Remove(aplicacion);
            return Save();
        }

        public bool existsById(int id)
        {
            return _db.Aplicaciones
                .Any(
                    a => a.IdAplicacion == id
                );
        }

        public bool existsByNombre(string nombre, int? idExcluir = null)
        {
            return _db.Aplicaciones.Any(a =>
                 a.Nombre.ToLower().Trim() == nombre.ToLower().Trim()
                 && (!idExcluir.HasValue || a.IdAplicacion != idExcluir.Value)
             );
        }

        public ICollection<Aplicacion> GetAll()
        {
            return _db.Aplicaciones.OrderBy(a => a.Nombre).ToList();
        }

        public Aplicacion? GetById(int id)
        {
            return _db.Aplicaciones.FirstOrDefault(a => a.IdAplicacion == id);
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0 ? true:false;
        }

        public bool Update(Aplicacion aplicacion)
        {
            aplicacion.FechaActualizado = DateTime.Now;
            _db.Aplicaciones.Update(aplicacion);
            return Save();
        }
    }
}
