using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Estrategias;  
using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practica_1_ordenada.Entidades
{
    public class Alumno : Persona
    {
        private int legajo;
        private double promedio;

        private IEstrategiaComparacion estrategia;//psrs udsr con el patrón estrategia, para poder cambiar la forma de comparar los alumnos sin tener que modificar la clase Alumno, por ejemplo, si quiero comparar por promedio en lugar de por legajo, puedo crear una nueva clase que implemente IEstrategiaComparacion y usar esa clase como estrategia, sin tener que modificar la clase Alumno

        public Alumno(string n, int d, int l, double p) : base(n, d)   //n=nombre, d=dni, l=legajo, p=promedio
        {
            legajo = l;
            promedio = p;
        }

        public int getLegajo() => legajo;
        public double getPromedio() => promedio;

        /* Esto es lo que se modifica ya no es necesario modificar la clase Alumno para cambiar la forma de comparar, 
         * sino que se puede cambiar la estrategia de comparación sin modificar la clase Alumno, 
         * lo importante es que el método sosIgual, sosMenor y sosMayor se basen en la estrategia de comparación, 
         * y no en un criterio fijo como el legajo o el promedio, de esta manera puedo tener diferentes estrategias de comparación 
         * para los alumnos, por ejemplo, una estrategia que compare por legajo, otra que compare por promedio, etc. 
         * y así puedo usar la misma colección para ordenar por diferentes criterios sin tener que modificar la clase Alumno 
        public override bool sosIgual(Comparable c)
        {
            return legajo == ((Alumno)c).legajo;
        }

        public override bool sosMenor(Comparable c)
        {
            return legajo < ((Alumno)c).legajo;
        }

        public override bool sosMayor(Comparable c)
        {
            return legajo > ((Alumno)c).legajo;
        }*/
        public void setEstrategia(IEstrategiaComparacion e)
        {
            estrategia = e;
        }
        /*
        public override bool sosIgual(Comparable c)
        {
            return estrategia.sosIgual(this, (Alumno)c);
        }

        public override bool sosMenor(Comparable c)
        {
            return estrategia.sosMenor(this, (Alumno)c);
        }

        public override bool sosMayor(Comparable c)
        {
            return estrategia.sosMayor(this, (Alumno)c);
        }
        */

        public override bool sosMenor(Comparable c)
        {
            return estrategia.sosMenor(this, (Alumno)c);
        }

        public override bool sosMayor(Comparable c)
        {
            return estrategia.sosMayor(this, (Alumno)c);
        }

        public override bool sosIgual(Comparable c)
        {
            return estrategia.sosIgual(this, (Alumno)c);
        }



        public override string ToString()
        {
            return $"Nombre: {getNombre()} | DNI: {getDNI()} | Legajo: {legajo} | Promedio: {promedio}";
        }



    }
}
