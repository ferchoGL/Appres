using Appres.Models;
using AutoMapper;

namespace Appres.Services
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<CuentaModel, CuentaCreacionViewModel>();
            CreateMap<TransaccionModel, TransaccionActualizarViewModel>().ReverseMap();
        }
    }
}
