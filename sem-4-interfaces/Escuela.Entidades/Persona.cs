namespace Escuela.Entidades
{
    public abstract class Persona
    {
        private string _dni;

        public string Nombre { get; set; }
        public string DNI => _dni; // Solo lectura

        protected Persona(string nombre, string dni)
        {
            Nombre = nombre;
            _dni = dni;
        }

        public virtual string ObtenerIdentidad()
        {
            return $"{Nombre} ({DNI})";
        }
    }
}