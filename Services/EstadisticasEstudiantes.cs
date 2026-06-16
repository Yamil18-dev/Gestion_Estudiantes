using GestionEstudiantes.Models;

namespace GestionEstudiantes.Services
{
    public class EstadisticasEstudiantes
    {
        public int TotalEstudiantes
        {
            get;
            set;
        }

        public double PromedioGeneral
        {
            get;
            set;
        }

        public Estudiante? MejorEstudiante
        {
            get;
            set;
        }

        public Estudiante? PeorEstudiante
        {
            get;
            set;
        }

        public int Aprobados
        {
            get;
            set;
        }

        public int Reprobados
        {
            get;
            set;
        }
    }
}