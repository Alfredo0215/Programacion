//------------------------------------------------------------
//Clase que representa a un celular.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

namespace PO26B_FSA
{
    public class Celular
    {
        //---------------------------------------------------------------------
        // Atributos.
        //---------------------------------------------------------------------
        private bool encendido;
        private string sistemaOperativo;
        private string marca;
        private string modelo;

        //---------------------------------------------------------------------
        // Constructor.
        //---------------------------------------------------------------------
        public Celular(string sistemaOperativo, string modelo, string marca)
        {
            this.sistemaOperativo = sistemaOperativo;
            this.modelo = modelo;
            this.marca = marca;
            this.encendido = false;
        }

        //---------------------------------------------------------------------
        // Enciende el celular.
        //---------------------------------------------------------------------
        public void Encender()
        {
            encendido = true;
        }
        //---------------------------------------------------------------------
        // Apaga el celular.
        //---------------------------------------------------------------------
        public void Apagar()
        {
            encendido = false;
        }
        //---------------------------------------------------------------------
        // Devuelve true si el celular está encendido.
        //---------------------------------------------------------------------
        public bool GetEncendido()
        {
            return encendido;
        }
        //---------------------------------------------------------------------
        // Devuelve el sistema operativo.
        //---------------------------------------------------------------------
        public string GetSistemaOperativo()
        {
            return sistemaOperativo;
        }
        //---------------------------------------------------------------------
        // Devuelve la marca.
        //---------------------------------------------------------------------
        public string GetMarca()
        {
            return marca;
        }
        //---------------------------------------------------------------------
        // Devuelve el modelo.
        //---------------------------------------------------------------------
        public string GetModelo()
        {
            return modelo;
        }
    }
}
