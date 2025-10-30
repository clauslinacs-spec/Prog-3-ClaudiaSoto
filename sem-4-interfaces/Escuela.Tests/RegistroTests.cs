using Xunit;
using Escuela.Entidades;
using Escuela.Entidades.Interfaces;

namespace Escuela.Tests
{
    public class RegistroTests
    {
        [Fact]
        public void RegistrarIngreso_Alumno_DeberiaRetornarTextoCorrecto()
        {
            var alumno = new Alumno("Claudia", "12345678", 1001);
            var resultado = Registro.RegistrarIngreso(alumno);
            Assert.Contains("alumno Claudia", resultado);
        }

        [Fact]
        public void RegistrarIngreso_Interface_DeberiaUsarObtenerID()
        {
            var profesor = new Profesor("Jose", "98765432", "Matemática");
            var resultado = Registro.RegistrarIngreso((Interfaces.IIdentificable)profesor);
            Assert.Contains("98765432", resultado);
        }
    }
}