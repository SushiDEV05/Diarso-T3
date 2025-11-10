using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class Adaptador
    {
        public static string Solicitud(string soli)
        {
            if (soli == "Se solicita carga junto con sus datos")
            {
                return "Solicitud enviada";
            }
            else
            {
                return "";
            }

        }
    }
}
