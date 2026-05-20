using TestAltamira.Data;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;
using TestAltamira.Repository.IRepository;

namespace TestAltamira.Repository
{
    public class TicketRepository : ITicketRepository
    {

        private readonly ApplicationDbContext _db;
        public TicketRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Create(Ticket ticket)
        {
            ticket.FechaCreado = DateTime.Now;
            ticket.Estado = "ABIERTO";
            _db.Tickets.Add(ticket);
            return Save();

        }

        public bool Delete(Ticket ticket)
        {
            throw new NotImplementedException();
        }

        public bool existsById(int id)
        {
            return _db.Tickets.Any(t => t.IdTicket == id);
        }

        public bool existsByTitulo(string titulo, int? idExcluir = null)
        {
            return _db.Tickets.Any(t =>
                 t.Titulo.ToLower().Trim() == titulo.ToLower().Trim()
                 && (!idExcluir.HasValue || t.IdTicket != idExcluir.Value)
             );
        }

        public ICollection<Ticket> GetAll()
        {
            return _db.Tickets.OrderBy(t => t.IdTicket).ToList();
        }

        public Ticket? GetById(int id)
        {
            return _db.Tickets.FirstOrDefault(t => t.IdTicket == id);
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0 ? true : false;
        }

        public bool Update(Ticket ticket)
        {
            ticket.FechaActualizado = DateTime.Now;
            _db.Tickets.Update(ticket);
            return Save();
        }






        public ICollection<Ticket> GetTicketsFiltrados(TicketFiltroDto filtro)
        {
            var query = _db.Tickets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Estado))
            {
                query = query.Where(t => t.Estado == filtro.Estado.ToUpper().Trim());
            }

            if (filtro.IdAplicacion.HasValue)
            {
                query = query.Where(t => t.IdAplicacion == filtro.IdAplicacion.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Prioridad))
            {
                query = query.Where(t => t.Prioridad == filtro.Prioridad.ToUpper().Trim());
            }

            if (filtro.FechaInicio.HasValue)
            {
                query = query.Where(t => t.FechaCreado >= filtro.FechaInicio.Value);
            }

            if (filtro.FechaFin.HasValue)
            {
                query = query.Where(t => t.FechaCreado <= filtro.FechaFin.Value);
            }

            query = filtro.OrdenarPor?.ToLower() switch
            {
                "estado" => filtro.DireccionOrden == "desc"
                    ? query.OrderByDescending(t => t.Estado)
                    : query.OrderBy(t => t.Estado),

                "prioridad" => filtro.DireccionOrden == "desc"
                    ? query.OrderByDescending(t => t.Prioridad)
                    : query.OrderBy(t => t.Prioridad),

                "fecha" => filtro.DireccionOrden == "desc"
                    ? query.OrderByDescending(t => t.FechaCreado)
                    : query.OrderBy(t => t.FechaCreado),

                _ => filtro.DireccionOrden == "desc"
                    ? query.OrderByDescending(t => t.IdTicket)
                    : query.OrderBy(t => t.IdTicket)
            };

            query = query
                .Skip((filtro.Pagina - 1) * filtro.TamanoPagina)
                .Take(filtro.TamanoPagina);

            return query.ToList();
        }
    }
}
