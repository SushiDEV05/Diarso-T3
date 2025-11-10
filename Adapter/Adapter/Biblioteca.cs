using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class Biblioteca
    {
        public static void recibeSolicitud(string mensaje)
        {
            if (mensaje == "Solicitud enviada")
            {
                Console.WriteLine("Solicitud entregada con éxito");
            }
            else
            {
                Console.WriteLine("ERROR");
            }
        }
    }
}
