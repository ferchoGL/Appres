using Appres.Models;
using AutoMapper;

namespace Appres.Services
{
    public class AutoMapperProfiles : Profile
    {
        /// <summary>
        /// Perfil de AutoMapper que define las reglas de mapeo entre modelos de dominio y view models.
        /// </summary>
        /// <remarks>
        /// - Centraliza las configuraciones de mapeo para que <see cref="IMapper"/> pueda inyectarse y usarse
        ///   en controladores y servicios (p. ej. para convertir entidades recuperadas desde repositorios a ViewModels).
        /// - Estos mapeos facilitan la separación entre la capa de persistencia (repositorios) y la capa de presentación
        ///   (view models) sin exponer directamente entidades de dominio en las vistas.
        /// </remarks>
        public AutoMapperProfiles()
        {
            CreateMap<CuentaModel, CuentaCreacionViewModel>();
            CreateMap<TransaccionModel, TransaccionActualizarViewModel>().ReverseMap();
        }
    }
}
