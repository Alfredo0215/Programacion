//------------------------------------------------------------
//Clase que representa a una mujer.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

using System;

namespace PO26B_FSA
{
    internal class CMujer : CPersona
    {
        //---------------------------------------------------------------------
        // Atributos.
        //---------------------------------------------------------------------
        private int cantidadOvulos;

        // static: una sola instancia compartida, para que dos objetos creados
        // en el mismo instante no reciban la misma semilla.
        private static Random numRandom = new Random();

        //---------------------------------------------------------------------
        // Constructor.
        //---------------------------------------------------------------------
        public CMujer(int altura, double peso) : base(altura, peso, 0)
        {
            IniciaProduccionOvulos();
        }

        //---------------------------------------------------------------------
        // Genera la cantidad de óvulos (entre 1 y 2 millones) y la
        // devuelve.
        //---------------------------------------------------------------------
        public int IniciaProduccionOvulos()
        {
            return cantidadOvulos = numRandom.Next(1000000, 2000000);
        }

        //---------------------------------------------------------------------
        // Factor reproductivo en millones de óvulos (reserva total).
        // Se divide entre 1000000.0 para no perder los decimales.
        //---------------------------------------------------------------------
        protected override string GetFactorReproductivo()
        {
            return $"{cantidadOvulos / 1000000.0:0.##} millones de óvulos";
        }
    }
}
