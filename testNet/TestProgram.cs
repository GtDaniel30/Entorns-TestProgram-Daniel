

using System;
using LogicaNegocio;
using Xunit;

namespace LogicaNegocio.Tests
{
    /// <summary>
    /// Clase de pruebas unitarias para la clase Calculadora
    /// </summary>
    public class CalculadoraTests
    {
        private readonly Calculadora _calculadora;

        /// <summary>
        /// Constructor que inicializa el objeto a testear
        /// </summary>
        public CalculadoraTests()
        {
            _calculadora = new Calculadora();
        }

        // 1️⃣ TEST DE SUMA
        [Fact]
        public void Sumar_DeberiaFuncionarCorrectamente()
        {
            Assert.Equal(5, _calculadora.Sumar(2, 3));
            Assert.Equal(0, _calculadora.Sumar(-2, 2));
            Assert.NotEqual(10, _calculadora.Sumar(3, 3));
        }

        // 2️⃣ TEST DE RESTA
        [Fact]
        public void Restar_DeberiaFuncionarCorrectamente()
        {
            Assert.Equal(1, _calculadora.Restar(3, 2));
            Assert.Equal(-1, _calculadora.Restar(2, 3));
            Assert.NotEqual(5, _calculadora.Restar(10, 3));
        }

        // 3️⃣ TEST DE MULTIPLICACIÓN
        [Fact]
        public void Multiplicar_DeberiaFuncionarCorrectamente()
        {
            Assert.Equal(6, _calculadora.Multiplicar(2, 3));
            Assert.Equal(0, _calculadora.Multiplicar(5, 0));
            Assert.NotEqual(10, _calculadora.Multiplicar(3, 3));
        }

        // 4️⃣ TEST DE DIVISIÓN
        [Fact]
        public void Dividir_DeberiaFuncionarCorrectamente()
        {
            Assert.Equal(2, _calculadora.Dividir(6, 3));
            Assert.Equal(5, _calculadora.Dividir(10, 2));
            Assert.Throws<DivideByZeroException>(() => _calculadora.Dividir(5, 0));
        }

        // 5️⃣ TEST DE NÚMERO PAR
        [Fact]
        public void EsPar_DeberiaDetectarNumerosPares()
        {
            Assert.True(_calculadora.EsPar(4));
            Assert.False(_calculadora.EsPar(3));
            Assert.True(_calculadora.EsPar(0));
        }
    }
}
