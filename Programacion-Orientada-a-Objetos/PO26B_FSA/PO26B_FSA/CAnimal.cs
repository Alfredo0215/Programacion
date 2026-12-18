//------------------------------------------------------------
//Clase que representa a un animal.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

namespace PO26B_FSA
{
    internal class CAnimal : CSerVivo
    {
        //---------------------------------------------------------------------
        // Atributos.
        //---------------------------------------------------------------------
        protected int numExtremidades;
        protected string tipoSangre;
        protected int nivelInstinto;
        protected int altura;
        protected double peso;
        protected int sexo;

        //---------------------------------------------------------------------
        // Constructor.
        //---------------------------------------------------------------------
        public CAnimal(int altura, double peso, int sexo) : base()
        {
            this.altura = altura;
            this.peso = peso;
            this.sexo = sexo;
            numExtremidades = 0;
            tipoSangre = "";
            nivelInstinto = 0;
        }

        //---------------------------------------------------------------------
        // Implementa el método abstracto respirar para la clase.
        //---------------------------------------------------------------------
        public override string Respirar()
        {
            return "Animal respirando por instinto";
        }
    }
}
