using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Estrategias;
using Practica_1_ordenada.Interfaces;
using Practica_1_ordenada.Colecciones;  
using Practica_1_ordenada.Utils;    
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Utils
{

    public static class Funciones 
    {
        private static Random azar = new Random();

        public static void llenarAlumnos(Coleccionable c)
        {
            string[] nombres = { "Juan", "Ana", "Luis", "Sofia", "Pedro", "Lucia", "Carlos", "Maria", "Diego", "Valentina", "Javier", "Camila", "Mateo", "Florencia", "Andres", "Paula", "Nicolas", "Julieta" };


            for (int i = 0; i < 20; i++)
            {
                string nombre = nombres[azar.Next(nombres.Length)];
                int dni = azar.Next(25000000, 55000000);
                int legajo = azar.Next(100, 1000);
                double promedio = Math.Round(azar.NextDouble() * 10, 2);

                Alumno a = new Alumno(nombre, dni, legajo, promedio);
                a.setEstrategia(new CompararPorDNI());
                c.agregar(a);
            }
        }

        public static void informar(Coleccionable c)
        {
            Console.WriteLine("Cantidad: " + c.cuantos());

            Console.WriteLine("Mínimo: ");
            Console.WriteLine(c.minimo());

            Console.WriteLine("Máximo: ");
            Console.WriteLine(c.maximo());

            /*




            Console.WriteLine("Cantidad: " + c.cuantos());                     // CANTIDAD DE ELEMENTOS
            Console.WriteLine("Dni del minimo: ");
            Console.WriteLine(((Alumno)c.minimo()).getDNI());    // MÍNIMO 
            Console.WriteLine("DNI del Maximo: ");
            Console.WriteLine(((Alumno)c.maximo()).getDNI());    // Maximo

            */


            /*// BUSCAR UN ELEMENTO EN LA COLECCIÓN deberia ser mas automatico  solo  busca dni
            Console.Write(" Ingrese un número para buscar: ");
            int valor = int.Parse(Console.ReadLine());
            Comparable buscado = new Alumno("aux", 0, valor, 0); // creo un objeto Numero con el valor ingresado para usar el método contiene muy importante sino tendria que fijarme en el valor de cada coleccionable 

            if (c.contiene(buscado))
            {
                Console.WriteLine("El número leído está en la colección");
            }
            else
            {
                Console.WriteLine("El número leído no está en la colección");
            }
            */


            /* Para el ejercicio 9 de la practica 2 comento este segmento  
            Console.WriteLine("Buscar por: 1-DNI  2-Legajo  3-Nombre  4-Promedio");
            int opcion = int.Parse(Console.ReadLine());

            Comparable buscado;
            switch (opcion)
            {
                case 1: // DNI
                    Console.Write("Ingrese DNI: ");
                    int dni = int.Parse(Console.ReadLine());
                    buscado = new Alumno("", dni, 0, 0);
                    Console.WriteLine("Comparando " + ((Alumno)buscado).getDNI());
                    ((Alumno)buscado).setEstrategia(new CompararPorDNI());
                    break;

                case 2: // Legajo
                    Console.Write("Ingrese Legajo: ");
                    int legajo = int.Parse(Console.ReadLine());
                    buscado = new Alumno("", 0, legajo, 0);
                    ((Alumno)buscado).setEstrategia(new CompararPorLegajo());
                    break;

                case 3: // Nombre
                    Console.Write("Ingrese Nombre: ");
                    string nombre = Console.ReadLine();
                    buscado = new Alumno(nombre, 0, 0, 0);
                    ((Alumno)buscado).setEstrategia(new CompararPorNombre());
                    break;

                case 4: // Promedio
                    Console.Write("Ingrese Promedio: ");
                    double promedio = double.Parse(Console.ReadLine());
                    buscado = new Alumno("", 0, 0, promedio);
                    ((Alumno)buscado).setEstrategia(new CompararPorPromedio());
                    break;

                default:
                    return;
            }


            // BUSCAR UN ELEMENTO EN LA COLECCIÓN usando la estrategia seleccionada pero .....
            if (c.contiene(buscado))
            {
                Console.WriteLine("Está en la colección");
            }
            else
            {
                Console.WriteLine("No está en la colección");
            }
            */

        }

        public static void informarIterador(Iterable i)
        {
            Iterador iter = i.crearIterador();
            Console.WriteLine("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");

            while (iter.fin())
            {
                Alumno a = (Alumno)iter.actual();
                Console.WriteLine("Nombre: " + a.getNombre() + ", DNI: " + a.getDNI() + ", Legajo: " + a.getLegajo() + ", Promedio: " + a.getPromedio());
                iter.siguiente();
            }

            return;

        }

        //Practica 2 ejercicio 9, para cambiar la estrategia de comparación de los alumnos en la colección

        public static void seleccionEstrategia(Iterable c)
        {
            Console.WriteLine("Seleccionar estrategia de comparación: 1-DNI  2-Legajo  3-Nombre  4-Promedio");
            int opcion = int.Parse(Console.ReadLine());
            switch (opcion)
            {
                case 1: // DNI
                    cambiarEstrategia(c,new CompararPorDNI());
                    break;
                case 2: // Legajo
                    cambiarEstrategia(c, new CompararPorLegajo());
                    break;
                case 3: // Nombre
                    cambiarEstrategia(c, new CompararPorNombre());
                    break;
                case 4: // Promedio
                    cambiarEstrategia(c, new CompararPorPromedio());
                    break;
                default:
                    Console.WriteLine("Solo las opciones validas");
                    return;
            }
        }



        public static void cambiarEstrategia(Iterable c, IEstrategiaComparacion estrategia)
        {
            Iterador it = c.crearIterador();

            while (!it.fin())
            {
                Alumno a = (Alumno)it.actual();
                a.setEstrategia(estrategia);
                it.siguiente();
            }


        }




    }


}
