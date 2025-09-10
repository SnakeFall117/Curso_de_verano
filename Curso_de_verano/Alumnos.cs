using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Curso_de_verano
{
    internal class Alumnos
    {
        public int edad;
        public string nombre;
        public string curp;
        public int horascurso;
        public string cursodeverano;
        public void pedir()
        {
            Console.WriteLine("Ingresa tu edad: ");
            edad = Convert.ToInt32(Console.ReadLine());
            if (edad <= 3)
            {
                cursodeverano = "Disculpe, no hay cursos disponibles";
            }
            else if (edad >= 4 && edad <= 10)
            {
                cursodeverano = "Su curso es: Curso infantil";
            }
            else if (edad >= 11 && edad <= 16)
            {
                cursodeverano = "Su curso es: Curso Juvenil";
            }
            else if (edad >= 17)
            {
                cursodeverano="Su curso es: Curso libre";
            }
            else { Console.WriteLine("Ingrese una edad válida"); }
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.WriteLine("Ingrese su CURP: ");
            curp = Console.ReadLine();
            Console.WriteLine("Ingrese sus horas del curso");
            horascurso = Convert.ToInt32(Console.ReadLine());
        }
        public void devolver()
        {
            Console.WriteLine("La edad del alumno es: " + edad);
            Console.WriteLine(cursodeverano);
            Console.WriteLine("El nombre del alumno es: " + nombre);
            Console.WriteLine("El curp del alumno es: " + curp);
            Console.WriteLine("Las horas de curso serán: " + horascurso + "hora/s");
        }
    }
}
