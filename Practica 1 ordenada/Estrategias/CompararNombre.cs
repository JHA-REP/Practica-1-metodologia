using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Estrategias
{
    public class CompararPorNombre : IEstrategiaComparacion
    {
        public bool sosIgual(Alumno a1, Alumno a2)
        {
            return a1.getNombre() == a2.getNombre();
        }

        public bool sosMenor(Alumno a1, Alumno a2)
        {
            return a1.getNombre().CompareTo(a2.getNombre()) < 0;
        }

        public bool sosMayor(Alumno a1, Alumno a2)
        {
            return a1.getNombre().CompareTo(a2.getNombre()) > 0;
        }
    }
}
