using GestionEstudiantes.Exceptions;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace GestionEstudiantes.Pages.Estudiantes
{
    public class IndexModel
    : PageModel
    {
        private readonly
        EstudianteService
        _service;

        private readonly
        ILogger<IndexModel>
        _logger;

        public IndexModel(
            EstudianteService service,
            ILogger<IndexModel> logger
        )
        {
            _service =
                service;

            _logger =
                logger;
        }

        public List<Estudiante>
        Estudiantes
        {
            get;
            set;
        }
        =
        new();

        [BindProperty(
            SupportsGet = true
        )]
        public string?
        Buscar
        {
            get;
            set;
        }
        [BindProperty(
    SupportsGet = true
)]
     
        public double?
        PromedioMin
        {
            get;
            set;
        }

        [BindProperty(
            SupportsGet = true
        )]
        public double?
        PromedioMax
        {
            get;
            set;
        }

        [BindProperty(
            SupportsGet = true
        )]
        public string?
        Categoria
        {
            get;
            set;
        }

        [BindProperty(
            SupportsGet = true
        )]
        public string?
        Estado
        {
            get;
            set;
        }

        public EstadisticasEstudiantes?
        Estadisticas
        {
            get;
            set;
        }

        [BindProperty]

        public Estudiante
        NuevoEstudiante
        {
            get;
            set;
        }
        =
        new();

        public string?
        MensajeExito
        {
            get;
            set;
        }

        public string?
        MensajeError
        {
            get;
            set;
        }

        public async Task
OnGetAsync()
        {
            await
            CargarDatosAsync();

            if (
                !string.IsNullOrWhiteSpace(
                    Buscar
                )
            )
            {
                Estudiantes =
                    Estudiantes
                    .Where(
                        e =>
                        e.Nombre.Contains(
                            Buscar,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    .ToList();
            }

            if (
                PromedioMin.HasValue
            )
            {
                Estudiantes =
                    Estudiantes
                    .Where(
                        e =>
                        e.Promedio >=
                        PromedioMin.Value
                    )
                    .ToList();
            }

            if (
                PromedioMax.HasValue
            )
            {
                Estudiantes =
                    Estudiantes
                    .Where(
                        e =>
                        e.Promedio <=
                        PromedioMax.Value
                    )
                    .ToList();
            }

            if (
                !string.IsNullOrWhiteSpace(
                    Categoria
                )
            )
            {
                Estudiantes =
                    Estudiantes
                    .Where(
                        e =>
                        e.ObtenerCategoria()
                        ==
                        Categoria
                    )
                    .ToList();
            }

            if (
                !string.IsNullOrWhiteSpace(
                    Estado
                )
            )
            {
                if (
                    Estado ==
                    "Aprobado"
                )
                {
                    Estudiantes =
                        Estudiantes
                        .Where(
                            e =>
                            e.EstaAprobado()
                        )
                        .ToList();
                }
                else if (
                    Estado ==
                    "Reprobado"
                )
                {
                    Estudiantes =
                        Estudiantes
                        .Where(
                            e =>
                            !e.EstaAprobado()
                        )
                        .ToList();
                }
            }
        }

        public async Task<
            IActionResult
        >
        OnPostAsync()
        {
            if (
                !ModelState
                .IsValid
            )
            {
                await
                CargarDatosAsync();

                return Page();
            }

            try
            {
                var nuevo =
                    await
                    _service
                    .AgregarAsync(
                        NuevoEstudiante
                    );

                MensajeExito =
                    $"Estudiante '{nuevo.Nombre}' agregado correctamente";

                NuevoEstudiante =
                    new();

                await
                CargarDatosAsync();

                return Page();
            }
            catch (
                ValidationException ex
            )
            {
                MensajeError =
                    ex.Message;

                _logger
                .LogWarning(
                    ex,
                    "Error validación"
                );
            }
            catch (
                BusinessException ex
            )
            {
                MensajeError =
                    ex.Message;

                _logger
                .LogWarning(
                    ex,
                    "Error negocio"
                );
            }
            catch (
                Exception ex
            )
            {
                MensajeError =
                    "Ocurrió un error";

                _logger
                .LogError(
                    ex,
                    "Error guardar"
                );
            }

            await
            CargarDatosAsync();

            return Page();
        }

        public async Task<
            IActionResult
        >
        OnPostDeleteAsync(
            int id
        )
        {
            try
            {
                await
                _service
                .EliminarAsync(
                    id
                );

                MensajeExito =
                    "Estudiante eliminado correctamente";
            }
            catch (
                Exception ex
            )
            {
                MensajeError =
                    ex.Message;

                _logger
                .LogError(
                    ex,
                    "Eliminar"
                );
            }

            await
            CargarDatosAsync();

            return Page();
        }

        private async Task
        CargarDatosAsync()
        {
            try
            {
                Estudiantes =
                    await
                    _service
                    .ObtenerTodosAsync();

                Estadisticas =
                    await
                    _service
                    .ObtenerEstadisticasAsync();
            }
            catch (
                Exception ex
            )
            {
                MensajeError =
                    "Error cargando datos";

                _logger
                .LogError(
                    ex,
                    "Carga"
                );

                Estudiantes =
                    new();
            }
        }
    }
}
