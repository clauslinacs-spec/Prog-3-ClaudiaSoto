using Escuela.Entidades.Interfaces;

namespace Escuela.Entidades
{
    public class Alumno : Persona, IIdentificable
    {
        public int Legajo { get; set; }

        public Alumno(string nombre, string dni, int legajo)
            : base(nombre, dni)
        {
            Legajo = legajo;
        }

        public override string ObtenerIdentidad()
        {
            return $"{base.ObtenerIdentidad()} - Legajo: {Legajo}";
        }

        public string ObtenerID() => Legajo.ToString();
    }
}