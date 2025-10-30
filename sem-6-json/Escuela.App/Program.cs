using Microsoft.Extensions.Configuration;
using Escuela.Datos;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json");

var config = builder.Build();
string? cadenaConexion = config.GetConnectionString("MiCadena");
if (cadenaConexion == null)
    throw new InvalidOperationException("Connection string 'MiCadena' not found.");

var repo = new RepositorioAlumno(new ConfiguracionDB(cadenaConexion));
repo.MostrarAlumnos();
