namespace Escuela.Entidades
{
    public class Materia
    {
        public string Nombre { get; set; }
        public int Creditos { get; set; }

        public Materia(string nombre, int creditos)
        {
            if (creditos < 0)
                throw new ArgumentException("Los créditos no pueden ser negativos.");

            Nombre = nombre;
            Creditos = creditos;
        }

        public bool EsMateriaPesada()
        {
            return Creditos >= 5;
        }
    }
}