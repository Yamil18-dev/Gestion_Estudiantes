namespace GestionEstudiantes.Exceptions
{
    public class InfrastructureException
        :
        Exception
    {
        public InfrastructureException(
            string message,
            Exception inner
        )
        :
        base(
            message,
            inner
        )
        {
        }
    }
}