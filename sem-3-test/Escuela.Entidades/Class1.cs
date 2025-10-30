namespace Escuela.Entidades
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string DNI { get; set; }

        public Persona(string nombre, string dni)
        {
            Nombre = nombre;
            DNI = dni;
        }

        public virtual string ObtenerIdentidad()
        {
            return $"{Nombre} ({DNI})";
        }
    }
}
