using AutoMapper;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;

namespace TestAltamira.Mapping
{
    public class TicketComentarioProfile: Profile
    {
        public TicketComentarioProfile()
        {
            CreateMap<TicketComentario, TicketComentarioDto>().ReverseMap();
            CreateMap<TicketComentario, CreateTicketComentarioDto>().ReverseMap();
        }
    }
}
