using Practica_1_ordenada.Estrategias;
using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Colecciones
{
   public class Conjunto : Coleccionable, Iterable
    { 
        private ArrayList elementos = new ArrayList();

        public void agregar(Comparable c)
        {
            if (!contiene(c))
                elementos.Add(c);
        }

        public bool contiene(Comparable c) //aca en realidad no estoy comparando todos los atributos solo uno  
        {
            foreach (Comparable e in elementos)
                if (c.sosIgual(e)) return true; 
            return false;
        }   

        public bool pertenece(Comparable c) => contiene(c); //que voludes solo porque le puse otro nombre a la funcion no significa que haga algo distinto pero obligado por interfas

        public int cuantos() => elementos.Count;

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

        public Iterador crearIterador()
        {
            return new IteradorConjunto(elementos);
        }





    }
}
