using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;

namespace GestionEstudiantes.Pages.Estudiantes
{
    public class EditarModel : PageModel
    {
        private readonly EstudianteService _service;

        public EditarModel(EstudianteService service)
        {
            _service = service;
        }

        [BindProperty]
        public Estudiante Estudiante { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Estudiante = await _service.ObtenerPorIdAsync(id);

            if (Estudiante == null)
                return RedirectToPage("./Index");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.EditarAsync(Estudiante);
            return RedirectToPage("./Index");
        }
    }
}