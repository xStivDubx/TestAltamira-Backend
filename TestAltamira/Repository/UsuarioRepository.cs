using TestAltamira.Data;
using TestAltamira.Models;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly ApplicationDbContext _db;

        public UsuarioRepository(ApplicationDbContext db)
        {
            _db = db;
        }


        public bool Create(Usuario usuario)
        {
            throw new NotImplementedException();
        }

        public bool Delete(Usuario usuario)
        {
            throw new NotImplementedException();
        }

        public bool existsById(int id)
        {
            throw new NotImplementedException();
        }

        public bool existsByNombre(string nombre)
        {
            throw new NotImplementedException();
        }

        public ICollection<Usuario> GetAll()
        {
            throw new NotImplementedException();
        }

        public Usuario? GetById(int id)
        {
            return _db.Usuarios.FirstOrDefault(u => u.IdUsuario == id);
        }

        public bool Save()
        {
            throw new NotImplementedException();
        }

        public bool Update(Usuario usuario)
        {
            throw new NotImplementedException();
        }
    }
}
