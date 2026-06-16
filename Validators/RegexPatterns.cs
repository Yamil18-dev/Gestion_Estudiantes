namespace GestionEstudiantes.Validators
{
    public static
    class RegexPatterns
    {
        public const string
        NombreValido =
        @"^[A-Za-zÁÉÍÓÚáéíóúÑñ]{1,10}(\s[A-Za-zÁÉÍÓÚáéíóúÑñ]{1,10}){1,5}$";

        public const string
        SoloLetras =
        @"^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]{1,50}$";

        public const string
        Email =
        @"^[^\s@]+@[^\s@]+\.[^\s@]+$";

        public const string
        Telefono =
        @"^(\+569|9)\d{8}$";

        public const string
        Rut =
        @"^\d{7,8}-[\dkK]$";

        public const string
        CodigoPostal =
        @"^\d{5}$";
    }
}