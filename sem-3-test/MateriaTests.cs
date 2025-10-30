using Xunit;
using Escuela.Entidades;

namespace Escuela.Tests
{
    public class MateriaTests
    {
        [Fact]
        public void EsMateriaPesada_DeberiaSerTrue_SiCreditosSonMayoresOIgualesA5()
        {
            var materia = new Materia("Matemática", 6);
            Assert.True(materia.EsMateriaPesada());
        }

        [Fact]
        public void EsMateriaPesada_DeberiaSerFalse_SiCreditosSonMenoresA5()
        {
            var materia = new Materia("Historia", 3);
            Assert.False(materia.EsMateriaPesada());
        }

        [Fact]
        public void Constructor_DeberiaLanzarExcepcion_SiCreditosSonNegativos()
        {
            Assert.Throws<ArgumentException>(() => new Materia("Física", -1));
        }
    }
}