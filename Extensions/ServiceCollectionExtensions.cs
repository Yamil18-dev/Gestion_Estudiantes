using GestionEstudiantes.Infrastructure;
using GestionEstudiantes.Repositories;
using GestionEstudiantes.Services;
using GestionEstudiantes.Validators;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection
        AddEstudiantesModule(
            this IServiceCollection services
        )
        {
            services.AddScoped(
                typeof(JsonFileService<>)
            );

            services.AddScoped
            <
                IEstudianteRepository,
                EstudianteRepository
            >();

            services.AddScoped
            <
                EstudianteService
            >();

            services.AddScoped
            <
                IValidator<Estudiante>,
                EstudianteValidator
            >();

            return services;
        }
    }
}