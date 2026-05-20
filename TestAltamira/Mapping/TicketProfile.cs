using AutoMapper;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;

namespace TestAltamira.Mapping
{
    public class TicketProfile : Profile
    {
        public TicketProfile()
        {
            CreateMap<Ticket, TicketDto>().ReverseMap();
            CreateMap<Ticket, CreateTicketDto>().ReverseMap();
        }
    }
}
