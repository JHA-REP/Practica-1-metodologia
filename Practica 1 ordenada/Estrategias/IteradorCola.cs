using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Practica_1_ordenada.Interfaces;
using System.Collections;

namespace Practica_1_ordenada.Colecciones
{
    public class IteradorCola : Iterador
    {
        private ArrayList elementos;
        private int indice = 0;

        public IteradorCola(ArrayList elementos)
        {
            this.elementos = elementos;
        }

        public bool fin()
        {
            return indice < elementos.Count;
        }

        public void siguiente()
        {
            indice++;
        }

        public object actual()
        {
            return elementos[indice];
        }
    }
}
