using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    internal class Interesados
    {
        public string Nombre {  get; set; }

        public Interesados(string nombre)
        {
            Nombre = nombre;
        }
        public void Actualizar()
        {
            Console.WriteLine($"{Nombre} notificado");
        }
    }
}
