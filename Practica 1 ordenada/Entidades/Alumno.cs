using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Entidades
{
    public class Alumno : Persona
    {
        private int legajo;
        private double promedio;

        public Alumno(string n, int d, int l, double p) : base(n, d)
        {
            legajo = l;
            promedio = p;
        }

        public int getLegajo() => legajo;
        public double getPromedio() => promedio;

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
        }
    }
}
