using TestAltamira.Models;
using TestAltamira.Models.Dtos;

namespace TestAltamira.Repository.IRepository
{
    public interface ITicketRepository
    {

        ICollection<Ticket> GetAll();
        Ticket? GetById(int id);

        bool existsById(int id);
        bool existsByTitulo(string titulo, int? idExcluir = null);
        bool Create(Ticket ticket);
        bool Update(Ticket ticket);
        bool Delete(Ticket ticket);
        bool Save();



        ICollection<Ticket> GetTicketsFiltrados(TicketFiltroDto filtro);
    }
}
