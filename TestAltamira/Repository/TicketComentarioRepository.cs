using TestAltamira.Data;
using TestAltamira.Models;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Repository
{
    public class TicketComentarioRepository : ITicketComentarioRepository
    {

        private readonly ApplicationDbContext _db;

        public TicketComentarioRepository(ApplicationDbContext db)
        {
            _db = db;
        }


        public bool Create(TicketComentario ticketComentario)
        {
            ticketComentario.FechaCreado = DateTime.Now;
            _db.TicketComentarios.Add(ticketComentario);
            return Save();

        }

        public ICollection<TicketComentario> GetAll()
        {
            return _db.TicketComentarios.OrderBy(t => t.FechaCreado).ToList();
        }

        public ICollection<TicketComentario> GetAllByTicketId(int idTicket)
        {
            return _db.TicketComentarios
                .Where(tc => tc.IdTicket == idTicket)
                .OrderBy(tc => tc.FechaCreado)
                .ToList();
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0 ? true : false;
        }
    }
}
