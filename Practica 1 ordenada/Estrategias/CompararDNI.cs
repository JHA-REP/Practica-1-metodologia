using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Estrategias
{
    public class CompararPorDNI : IEstrategiaComparacion
    {
        public bool sosIgual(Alumno a1, Alumno a2)
        {
            return a1.getDNI() == a2.getDNI();
        }

        public bool sosMenor(Alumno a1, Alumno a2)
        {
            return a1.getDNI() < a2.getDNI();
        }

        public bool sosMayor(Alumno a1, Alumno a2)
        {
            return a1.getDNI() > a2.getDNI();
        }
    }
}
