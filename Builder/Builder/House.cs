using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder
{
    internal class House
    {
        public int Almacen { get; set; }
        public bool Dni { get; set; }
        public bool Transporte { get; set; }


        public House(int almacen, bool dni, bool transporte)
        {
            Almacen = almacen;
            Dni = dni;
            Transporte = transporte;

        }

        public override string? ToString()
        {
            return $"Número de almacenes{(Almacen>0 ? " "+ Almacen : "")}{(Dni ? " con Validación" : "")}" +
                $"{(Transporte ? " con asignación de transporte" : "")}";
        }
    }
}
