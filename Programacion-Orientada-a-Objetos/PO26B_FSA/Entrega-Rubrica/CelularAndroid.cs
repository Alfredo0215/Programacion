//------------------------------------------------------------
//Clase que representa a un celular con Android.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

namespace PO26B_FSA
{
    public class CelularAndroid : Celular
    {
        //---------------------------------------------------------------------
        // Constructor. Fija el sistema operativo en "Android"; el resto
        // de los datos los guarda la clase base Celular.
        //---------------------------------------------------------------------
        public CelularAndroid(string modelo, string marca) : base("Android", modelo, marca)
        {
        }
    }
}
