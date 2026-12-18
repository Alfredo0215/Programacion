//------------------------------------------------------------
//Clase que representa a un celular con iOS.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

namespace PO26B_FSA
{
    public class CelularIos : Celular
    {
        //---------------------------------------------------------------------
        // Constructor. Fija el sistema operativo en "Ios"; el resto
        // de los datos los guarda la clase base Celular.
        //---------------------------------------------------------------------
        public CelularIos(string modelo, string marca) : base("Ios", modelo, marca)
        {
        }
    }
}
