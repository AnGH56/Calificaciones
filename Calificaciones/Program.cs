using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calificaciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Título del programa
            Console.WriteLine("=== Sistema de Promedio de Alumno ===\n");

            // Solicitar nombre del alumno
            Console.Write("Ingresa el nombre del alumno: ");
            string nombre = Console.ReadLine();

            // Solicitar calificaciones
            Console.Write("Ingresa la primera calificación: ");
            double c1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingresa la segunda calificación: ");
            double c2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingresa la tercera calificación: ");
            double c3 = Convert.ToDouble(Console.ReadLine());

            // Crear un objeto Alumno con los datos ingresados
            Alumno alumno = new Alumno(nombre, c1, c2, c3);

            // Calcular y mostrar el promedio
            alumno.CalcularPromedio();

            // Final del programa
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

        