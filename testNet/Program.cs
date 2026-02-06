using System;

namespace LogicaNegocio
{
    /// <summary>
    /// Clase que contiene operaciones matemáticas básicas.
    /// Será la clase que vamos a probar con tests unitarios.
    /// </summary>
    public class Calculadora
    {
        /// <summary>
        /// Suma dos números enteros
        /// </summary>
        public int Sumar(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Resta dos números enteros
        /// </summary>
        public int Restar(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Multiplica dos números enteros
        /// </summary>
        public int Multiplicar(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Divide dos números enteros.
        /// Lanza excepción si el divisor es 0.
        /// </summary>
        public int Dividir(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero");
            }

            return a / b;
        }

        /// <summary>
        /// Devuelve true si el número es par
        /// </summary>
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }
    }
}

