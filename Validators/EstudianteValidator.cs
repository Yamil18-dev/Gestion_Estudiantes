using System.Text.RegularExpressions;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Validators
{
    public class EstudianteValidator : IValidator<Estudiante>
    {
        private static readonly Regex NombreRegex =
            new(
                RegexPatterns.NombreValido,
                RegexOptions.Compiled
            );

        public ValidationResult Validate(
            Estudiante estudiante
        )
        {
            var result =
                new ValidationResult();

            if (estudiante == null)
            {
                result.AddError(
                    "General",
                    "Estudiante nulo"
                );

                return result;
            }

            if (
                string.IsNullOrWhiteSpace(
                    estudiante.Nombre
                )
            )
            {
                result.AddError(
                    "Nombre",
                    "Nombre requerido"
                );
            }
            else if (
                !NombreRegex.IsMatch(
                    estudiante.Nombre
                )
            )
            {
                result.AddError(
                    "Nombre",
                    "Solo letras"
                );
            }

            if (
                estudiante.Edad < 5
                ||
                estudiante.Edad > 99
            )
            {
                result.AddError(
                    "Edad",
                    "Edad inválida"
                );
            }

            if (
                estudiante.Promedio < 0
                ||
                estudiante.Promedio > 10
            )
            {
                result.AddError(
                    "Promedio",
                    "Promedio inválido"
                );
            }

            result.IsValid =
                result.Errors.Count == 0;

            return result;
        }

        public bool IsValid(
            Estudiante estudiante
        )
        {
            return Validate(
                estudiante
            ).IsValid;
        }
    }
}