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
            Conjunto conjunto = new Conjunto();

            Funciones.llenarAlumnos(pila);
            Funciones.llenarAlumnos(cola);
            Funciones.llenarAlumnos(conjunto);

            /*
            ColeccionMultiple multiple = new ColeccionMultiple(pila, cola);
            Funciones.informar(multiple);

            Console.WriteLine("Probando iterador Cola: "); // prectica 2 ejercicio 7
            Funciones.informarIterador(cola);
            Funciones.informarIterador(pila);
            Funciones.informarIterador(conjunto);
            */

            Funciones.seleccionEstrategia(pila); // practica 2 ejercicio 9 En mi caso hice un seleccionador de estrategia  VER LINEA 148 DE FUNCIONES  
            Funciones.informar(pila);
            Console.ReadLine();
            Funciones.seleccionEstrategia(pila); // practica 2 ejercicio 9
            Funciones.informar(pila);
            Console.ReadLine();
            Funciones.seleccionEstrategia(pila); // practica 2 ejercicio 9
            Funciones.informar(pila);
            Console.ReadLine();
            Funciones.seleccionEstrategia(pila); // practica 2 ejercicio 9
            Funciones.informar(pila);
            Console.ReadLine();

        }
    }
}