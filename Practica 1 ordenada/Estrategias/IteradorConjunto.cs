using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Estrategias
{
    public class IteradorConjunto : Iterador
    {
        private ArrayList elementos;
        private int indice;

        public IteradorConjunto(ArrayList elementos)
        {
            this.elementos = elementos;
            this.indice = 0;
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
