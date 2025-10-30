using Microsoft.Data.SqlClient;
using Escuela.Datos;
namespace Escuela.Datos
{
    public class RepositorioAlumno
    {
        /// <summary>
        /// Connection string used to establish database connection.
        /// </summary>
        private readonly string _cadena;

        public RepositorioAlumno(ConfiguracionDB config) => _cadena = config.CadenaConexion;

        public void MostrarAlumnos()
        {
            using var conexion = new SqlConnection(_cadena);
            conexion.Open();

            var comando = new SqlCommand("SELECT Id, Nombre, Legajo FROM Alumnos", conexion);
            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                Console.WriteLine($"ID: {lector.GetInt32(0)}, Nombre: {lector.GetString(1)}, Legajo: {lector.GetInt32(2)}");
            }
        }
    }
}