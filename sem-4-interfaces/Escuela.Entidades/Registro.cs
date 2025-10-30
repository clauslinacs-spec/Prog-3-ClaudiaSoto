using Escuela.Entidades.Interfaces;

namespace Escuela.Entidades
{
    public static class Registro
    {
        public static string RegistrarIngreso(Alumno alumno)
        {
            return $"Ingreso registrado para alumno {alumno.Nombre} - Legajo {alumno.Legajo}";
        }

        public static string RegistrarIngreso(Profesor profesor)
        {
            return $"Ingreso registrado para profesor {profesor.Nombre} - DNI {profesor.DNI}";
        }

        public static string RegistrarIngreso(Persona persona)
        {
            return $"Ingreso registrado para persona {persona.ObtenerIdentidad()}";
        }

        public static string RegistrarIngreso(IIdentificable entidad)
        {
            return $"Ingreso registrado para ID: {entidad.ObtenerID()}";
        }
    }
}