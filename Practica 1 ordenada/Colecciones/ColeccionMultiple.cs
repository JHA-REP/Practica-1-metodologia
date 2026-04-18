using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Colecciones
{
    public class ColeccionMultiple : Coleccionable
    {
        private Pila pila;
        private Cola cola;

        public ColeccionMultiple(Pila p, Cola c)
        {
            pila = p;
            cola = c;
        }

        public int cuantos() => pila.cuantos() + cola.cuantos();

        public Comparable minimo()
        {
            var pMin = pila.minimo();
            var cMin = cola.minimo();
            return pMin.sosMenor(cMin) ? pMin : cMin;
        }

        public Comparable maximo()
        {
            var pMax = pila.maximo();
            var cMax = cola.maximo();
            return pMax.sosMayor(cMax) ? pMax : cMax;
        }

        public void agregar(Comparable c) { }

        public bool contiene(Comparable c)
        {
            return pila.contiene(c) || cola.contiene(c);
        }
    }
}