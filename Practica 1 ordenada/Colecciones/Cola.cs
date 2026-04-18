using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Colecciones
{
    public class Cola : Coleccionable
    {
        private ArrayList elementos = new ArrayList();

        public void encolar(Comparable elem) => elementos.Add(elem);

        public Comparable desencolar()
        {
            Comparable e = (Comparable)elementos[0];
            elementos.RemoveAt(0);
            return e;
        }

        public int cuantos() => elementos.Count;

        public void agregar(Comparable c) => encolar(c);

        public Comparable minimo()
        {
            Comparable min = (Comparable)elementos[0];
            foreach (Comparable c in elementos)
                if (c.sosMenor(min)) min = c;
            return min;
        }

        public Comparable maximo()
        {
            Comparable max = (Comparable)elementos[0];
            foreach (Comparable c in elementos)
                if (c.sosMayor(max)) max = c;
            return max;
        }

        public bool contiene(Comparable c)
        {
            foreach (Comparable e in elementos)
                if (e.sosIgual(c)) return true;
            return false;
        }
    }
}