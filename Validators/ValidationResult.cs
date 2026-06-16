namespace GestionEstudiantes.Validators
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }

        public List<ValidationError> Errors { get; set; }
            = new();

        public void AddError(
            string propertyName,
            string errorMessage
        )
        {
            Errors.Add(
                new ValidationError(
                    propertyName,
                    errorMessage
                )
            );
        }

        public string GetErrorsSummary()
        {
            return string.Join(
                "; ",
                Errors.Select(
                    x =>
                    $"{x.PropertyName}: {x.ErrorMessage}"
                )
            );
        }
    }

    public class ValidationError
    {
        public string PropertyName { get; set; }

        public string ErrorMessage { get; set; }

        public ValidationError(
            string property,
            string message
        )
        {
            PropertyName = property;

            ErrorMessage = message;
        }
    }
}
