using TestAltamira.Models;

namespace TestAltamira.Repository.IRepository
{
    public interface ITicketComentarioRepository
    {
        ICollection<TicketComentario> GetAll();

        ICollection<TicketComentario> GetAllByTicketId(int idTicket);


        bool Create(TicketComentario ticketComentario);
        bool Save();
    }
}
