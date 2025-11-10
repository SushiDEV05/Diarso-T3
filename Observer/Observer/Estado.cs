using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    internal class Estado
    {
        public Interesados[] Interesados { get; set; } = new Interesados[0];


        public void AgregaInte(Interesados inte)
        {
            Interesados[] s2 = new Interesados[Interesados.Length + 1];

            // Copy elements from the original array
            for (int i = 0; i < Interesados.Length; i++)
            {
                s2[i] = Interesados[i];
            }
            s2[s2.Length - 1] = inte;
            Interesados = s2;

        }
        public void Publicar()
        {
            foreach (var inte in Interesados)
            {
                inte.Actualizar();
            }
        }
    }
}
