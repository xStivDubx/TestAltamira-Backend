using AutoMapper;
using TestAltamira.Models;
using TestAltamira.Models.Dtos;

namespace TestAltamira.Mapping
{
    public class AplicacionProfile : Profile
    {
        public AplicacionProfile()
        {
            CreateMap<Aplicacion, AplicacionDto>().ReverseMap();
            CreateMap<Aplicacion, CreateAplicacionDto>().ReverseMap();
        }
    }
}
