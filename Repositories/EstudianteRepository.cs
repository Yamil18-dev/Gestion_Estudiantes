using GestionEstudiantes.Infrastructure;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Repositories
{
    public class EstudianteRepository
        : IEstudianteRepository
    {
        private readonly
        JsonFileService<Estudiante>
        _jsonService;

        private readonly string _file;

        public EstudianteRepository(
            IWebHostEnvironment env,
            JsonFileService<Estudiante>
            jsonService
        )
        {
            _jsonService =
                jsonService;

            _file =
                Path.Combine(
                    env.ContentRootPath,
                    "Data",
                    "estudiantes.json"
                );
        }

        public async Task<List<Estudiante>>
        GetAllAsync()
        {
            return await Task.Run(
                () =>
                _jsonService
                .LoadFromFile(
                    _file
                )
            );
        }

        public async Task<Estudiante?>
        GetByIdAsync(
            int id
        )
        {
            var lista =
                await GetAllAsync();

            return
                lista
                .FirstOrDefault(
                    x =>
                    x.Id == id
                );
        }

        public async Task
        AddAsync(
            Estudiante estudiante
        )
        {
            var lista =
                await GetAllAsync();

            estudiante.Id =
                lista.Any()
                ?
                lista.Max(
                    x =>
                    x.Id
                ) + 1
                :
                1;

            lista.Add(
                estudiante
            );

            _jsonService
            .SaveToFile(
                lista,
                _file
            );
        }

        public async Task
        UpdateAsync(
            Estudiante estudiante
        )
        {
            var lista =
                await GetAllAsync();

            var actual =
                lista
                .FirstOrDefault(
                    x =>
                    x.Id ==
                    estudiante.Id
                );

            if (
                actual
                !=
                null
            )
            {
                actual.Nombre =
                    estudiante.Nombre;

                actual.Edad =
                    estudiante.Edad;

                actual.Promedio =
                    estudiante.Promedio;

                _jsonService
                .SaveToFile(
                    lista,
                    _file
                );
            }
        }

        public async Task
        DeleteAsync(
            int id
        )
        {
            var lista =
                await GetAllAsync();

            var estudiante =
                lista
                .FirstOrDefault(
                    x =>
                    x.Id == id
                );

            if (
                estudiante
                !=
                null
            )
            {
                lista.Remove(
                    estudiante
                );

                _jsonService
                .SaveToFile(
                    lista,
                    _file
                );
            }
        }

        public async Task<bool>
        ExistsAsync(
            int id
        )
        {
            var lista =
                await GetAllAsync();

            return
                lista.Any(
                    x =>
                    x.Id == id
                );
        }

        public async Task<int>
        CountAsync()
        {
            var lista =
                await GetAllAsync();

            return
                lista.Count;
        }
    }
}