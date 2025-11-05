using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calificaciones
{
    internal class Alumno
    {
        private string Nombre;
        private double Calif1;
        private double Calif2;
        private double Calif3; public Alumno(string nombre, double calif1, double calif2, double calif3)
        {
            Nombre = nombre;
            Calif1 = calif1;
            Calif2 = calif2;
            Calif3 = calif3;
        }

        public void CalcularPromedio()
        {
            // Calcular el promedio
            double promedio = (Calif1 + Calif2 + Calif3) / 3;

            // Mostrar resultados
            Console.WriteLine($"\nAlumno: {Nombre}");
            Console.WriteLine($"Promedio: {promedio:F2}");

            // Evaluar si el alumno aprobó o reprobó
            if (promedio >= 7)
                Console.WriteLine("Resultado: Aprobado uwu");
            else
                Console.WriteLine("Resultado: Reprobado T.T");
        }
    }
}

