using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Colecciones
{
    public class Pila : Coleccionable, Iterable 
    {
        private ArrayList elementos = new ArrayList();
        private int indice = 0;

        public void apilar(Comparable elem) => elementos.Add(elem);

        public Comparable desapilar()
        {
            int i = elementos.Count - 1;
            Comparable e = (Comparable)elementos[i];
            elementos.RemoveAt(i);
            return e;
        }

        public int cuantos() => elementos.Count;

        public void agregar(Comparable c) => apilar(c);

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
                if (c.sosIgual(e)) return true; //Prestar mucha atencion al detalle de como esta la estrategia porque tengo 2 objetos pero solo uno establesco la estrategia por eso tengo que fijarme en el objeto que tiene la estrategia para comparar
            return false;
        }
        public Iterador crearIterador()
        {
            return new IteradorPila(elementos);
        }

    }
}
