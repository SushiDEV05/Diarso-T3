using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder
{
    internal class HouseBuilder
    {
        private int almacen = 0;
        private bool dni=false;
        private bool transporte=false;
        public HouseBuilder()
        {

        }
        public House Build()
        {
            return new House(almacen, dni, transporte);
        }
        public HouseBuilder CAlmacen(int numero)
        {
            this.almacen = numero;
            return this;
        }
        public HouseBuilder ConDni()
        {
            this.dni=true;
            return this;
        }
        public HouseBuilder ConTransporte()
        {
            this.transporte=true;
            return this;
        }
    }
}
