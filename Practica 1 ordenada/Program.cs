using Practica_1_ordenada.Colecciones;
using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Interfaces;
using Practica_1_ordenada.Utils; 
using System.Collections;
using System;

namespace Practica_1_ordenada
{
    class Program
    {
        static void Main(string[] args)
        {
            Pila pila = new Pila();
            Cola cola = new Cola();

            Funciones.llenarAlumnos(pila);
            Funciones.llenarAlumnos(cola);

            ColeccionMultiple multiple = new ColeccionMultiple(pila, cola);
            Funciones.informar(multiple);
        }
    }
}