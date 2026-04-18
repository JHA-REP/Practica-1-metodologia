using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Entidades
{
    public class Numero : Comparable
    {
        private int valor;

        public Numero(int v)
        {
            valor = v;
        }

        public int getValor() => valor;

        public bool sosIgual(Comparable c)
        {
            return valor == ((Numero)c).valor;
        }

        public bool sosMenor(Comparable c)
        {
            return valor < ((Numero)c).valor;
        }

        public bool sosMayor(Comparable c)
        {
            return valor > ((Numero)c).valor;
        }
    }
}
