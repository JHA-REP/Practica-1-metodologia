using Practica_1_ordenada.Entidades;
using Practica_1_ordenada.Interfaces;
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
                c.agregar(a);
            }
        }

        public static void informar(Coleccionable c)
        {
            Console.WriteLine("Cantidad: " + c.cuantos());                     // CANTIDAD DE ELEMENTOS
            Console.WriteLine("Dni del minimo: ");
            Console.WriteLine(((Alumno)c.minimo()).getDNI());    // MÍNIMO 
            Console.WriteLine("DNI del Maximo: ");
            Console.WriteLine(((Alumno)c.maximo()).getDNI());    // Maximo

            Console.Write(" Ingrese un número para buscar: ");
            int valor = int.Parse(Console.ReadLine());
            // como ahora busco por legajo y no por dni, tengo que crear un alumno con el legajo igual al numero ingresado, el nombre y el promedio no importan para la busqueda, lo importante es el legajo, y el dni tampoco porque la comparación se hace por legajo
            Comparable buscado = new Alumno("aux", 0, valor, 0); // creo un objeto Numero con el valor ingresado para usar el método contiene muy importante sino tendria que fijarme en el valor de cada coleccionable 

            if (c.contiene(buscado))
            {
                Console.WriteLine("El número leído está en la colección");
            }
            else
            {
                Console.WriteLine("El número leído no está en la colección");
            }

        }

    }
}
