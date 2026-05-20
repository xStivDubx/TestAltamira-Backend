using TestAltamira.Models;

namespace TestAltamira.Repository.IRepository
{
    public interface ITicketHistorialRepository
    {

        ICollection<TicketHistorial> GetAll();

        bool Create(TicketHistorial aplicacion);
        bool Save();
    }
}
