//------------------------------------------------------------
//Clase que representa a un hombre.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

using System;

namespace PO26B_FSA
{
    internal class CHombre : CPersona
    {
        //---------------------------------------------------------------------
        // Atributos.
        //---------------------------------------------------------------------
        // static: una sola instancia compartida, para que dos objetos creados
        // en el mismo instante no reciban la misma semilla.
        private static Random numRandom = new Random();

        private int tasaProduccionEspermatozoides;

        //---------------------------------------------------------------------
        // Constructor.
        //---------------------------------------------------------------------
        public CHombre(int altura, double peso) : base(altura, peso, 1)
        {
            IniciaProduccionEspermatozoides();
        }

        //---------------------------------------------------------------------
        // Genera la tasa de producción de espermatozoides por día
        // (entre 100 y 169 millones) y la devuelve.
        //---------------------------------------------------------------------
        public int IniciaProduccionEspermatozoides()
        {
            return tasaProduccionEspermatozoides = numRandom.Next(100, 170) * 1000000;
        }

        //---------------------------------------------------------------------
        // Factor reproductivo en millones de espermatozoides por día.
        //---------------------------------------------------------------------
        protected override string GetFactorReproductivo()
        {
            return $"{tasaProduccionEspermatozoides / 1000000} millones de espermatozoides/día";
        }
    }
}
