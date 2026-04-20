using Practica_1_ordenada.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Interfaces
{
    //de esta manera puedo tener diferentes estrategias de comparación para los alumnos,
    //por ejemplo, una estrategia que compare por legajo, otra que compare por promedio, etc.
    //y así puedo usar la misma colección para ordenar por diferentes criterios sin tener que modificar la clase Alumno
    public interface IEstrategiaComparacion
    {
        bool sosIgual(Alumno a1, Alumno a2);
        bool sosMenor(Alumno a1, Alumno a2);
        bool sosMayor(Alumno a1, Alumno a2);
    }
}
