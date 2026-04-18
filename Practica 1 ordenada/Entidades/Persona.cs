using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Entidades
{
    public abstract class Persona : Comparable
    {
        private string nombre;
        private int dni;

        public Persona(string n, int d)
        {
            nombre = n;
            dni = d;
        }

        public string getNombre() => nombre;
        public int getDNI() => dni;

        public abstract bool sosIgual(Comparable c);
        public abstract bool sosMenor(Comparable c);
        public abstract bool sosMayor(Comparable c);
    }
}
