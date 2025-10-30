namespace Escuela.Entidades
{
    public class Profesor : Persona
    {
        public string Especialidad { get; set; }

        public Profesor(string nombre, string dni, string especialidad)
            : base(nombre, dni)
        {
            Especialidad = especialidad;
        }

        public string ObtenerEspecialidad()
        {
            return $"Profesor de {Especialidad}";
        }
    }
}