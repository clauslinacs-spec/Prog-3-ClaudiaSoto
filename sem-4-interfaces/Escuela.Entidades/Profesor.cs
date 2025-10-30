using Escuela.Entidades.Interfaces;

namespace Escuela.Entidades
{
    public class Profesor : Persona, IIdentificable, IMarcable
    {
        public string Especialidad { get; set; }

        public Profesor(string nombre, string dni, string especialidad)
            : base(nombre, dni)
        {
            Especialidad = especialidad;
        }

        public override string ObtenerIdentidad()
        {
            return $"{base.ObtenerIdentidad()} - Especialidad: {Especialidad}";
        }

        public string ObtenerID() => DNI;

        public string Marcar() => $"Ingreso registrado para profesor {Nombre}";
    }
}