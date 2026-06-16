using GestionEstudiantes.Models;
using GestionEstudiantes.Repositories;
using GestionEstudiantes.Validators;
using GestionEstudiantes.Exceptions;

namespace GestionEstudiantes.Services
{
    public class EstudianteService
    {
        private readonly
        IEstudianteRepository
        _repository;

        private readonly
        IValidator<Estudiante>
        _validator;

        public EstudianteService(
            IEstudianteRepository repository,
            IValidator<Estudiante> validator
        )
        {
            _repository =
                repository;

            _validator =
                validator;
        }

        public async Task<List<Estudiante>>
        ObtenerTodosAsync()
        {
            return await
                _repository
                .GetAllAsync();
        }
        public async Task<Estudiante> ObtenerPorIdAsync(int id)
        {
            var estudiantes = await _repository.GetAllAsync();

            return estudiantes.FirstOrDefault(e => e.Id == id);
        }

        public async Task<Estudiante>
        AgregarAsync(
            Estudiante estudiante
        )
        {
            var validacion =
                _validator
                .Validate(
                    estudiante
                );

            if (
                !validacion.IsValid
            )
            {
                throw new ValidationException(
                    validacion
                    .GetErrorsSummary()
                );
            }

            await
            _repository
            .AddAsync(
                estudiante
            );

            return estudiante;
        }

        public async Task
        EditarAsync(
            Estudiante estudiante
        )
        {
            var validacion =
                _validator
                .Validate(
                    estudiante
                );

            if (
                !validacion.IsValid
            )
            {
                throw new ValidationException(
                    validacion
                    .GetErrorsSummary()
                );
            }

            await
            _repository
            .UpdateAsync(
                estudiante
            );
        }

        public async Task
        EliminarAsync(
            int id
        )
        {
            await
            _repository
            .DeleteAsync(
                id
            );
        }

        public async Task<List<Estudiante>>
        BuscarAsync(
            string? nombre,
            int? edadMin,
            int? edadMax,
            double? promedioMin
        )
        {
            var estudiantes =
                await
                _repository
                .GetAllAsync();

            var resultado =
                estudiantes
                .AsEnumerable();

            if (
                !string.IsNullOrWhiteSpace(
                    nombre
                )
            )
            {
                resultado =
                    resultado
                    .Where(
                        e =>
                        e.Nombre
                        .Contains(
                            nombre,
                            StringComparison
                            .OrdinalIgnoreCase
                        )
                    );
            }

            if (
                edadMin.HasValue
            )
            {
                resultado =
                    resultado
                    .Where(
                        e =>
                        e.Edad >=
                        edadMin.Value
                    );
            }

            if (
                edadMax.HasValue
            )
            {
                resultado =
                    resultado
                    .Where(
                        e =>
                        e.Edad <=
                        edadMax.Value
                    );
            }

            if (
                promedioMin.HasValue
            )
            {
                resultado =
                    resultado
                    .Where(
                        e =>
                        e.Promedio >=
                        promedioMin.Value
                    );
            }

            return
                resultado
                .ToList();
        }

        public async Task<
            EstadisticasEstudiantes
        >
        ObtenerEstadisticasAsync()
        {
            var estudiantes =
                await
                _repository
                .GetAllAsync();

            if (
                !estudiantes.Any()
            )
            {
                return new();
            }

            return new()
            {
                TotalEstudiantes =
                    estudiantes
                    .Count(),

                PromedioGeneral =
                    estudiantes
                    .Average(
                        e =>
                        e.Promedio
                    ),

                MejorEstudiante =
                    estudiantes
                    .OrderByDescending(
                        e =>
                        e.Promedio
                    )
                    .First(),

                PeorEstudiante =
                    estudiantes
                    .OrderBy(
                        e =>
                        e.Promedio
                    )
                    .First(),

                Aprobados =
                    estudiantes
                    .Count(
                        e =>
                        e.EstaAprobado()
                    ),

                Reprobados =
                    estudiantes
                    .Count(
                        e =>
                        !e.EstaAprobado()
                    )
            };
        }
    }
}