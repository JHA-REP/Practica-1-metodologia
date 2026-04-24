using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Colecciones
{
    public class Cola : Coleccionable, Iterable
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

        // aca en contienen tengo el detalle de como esta la estrategia porque tengo 2 objetos pero solo uno establesco la estrategia por 
        //  eso tengo que fijarme en el objeto que tiene la estrategia para comparar, por ejemplo, si tengo una estrategia que compara por legajo,
        //  entonces tengo que fijarme en el legajo de ambos objetos para comparar, si tengo una estrategia que compara por promedio,
        //  entonces tengo que fijarme en el promedio de ambos objetos para comparar, etc. 
        public bool contiene(Comparable c)
        {
            foreach (Comparable e in elementos)
            {
                //Console.WriteLine("Comparando " + ((Alumno)c).getDNI() + " con " + ((Alumno)e).getDNI()); No encontraba el error cargaba mal el dni en legajo y no lo encotraba
                if (c.sosIgual(e))  //Porque al revez porque el objeto que tiene la estrategia es el que se compara con el objeto que se esta buscando, por ejemplo, si tengo una estrategia que compara por legajo, entonces tengo que fijarme en el legajo del objeto que tiene la estrategia para comparar con el legajo del objeto que se esta buscando, si tengo una estrategia que compara por promedio, entonces tengo que fijarme en el promedio del objeto que tiene la estrategia para comparar con el promedio del objeto que se esta buscando, etc.
                    return true;
                
            }
            return false;
        }

        public Iterador crearIterador()
        {
            return new IteradorCola(elementos);
        }
    }
}