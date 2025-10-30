namespace Escuela.Datos
{
    public class ConfiguracionDB
    {
        public string CadenaConexion { get; }

        public ConfiguracionDB(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
    }
}