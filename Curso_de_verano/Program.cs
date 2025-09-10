using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Curso_de_verano
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Alumnos objdatos = new Alumnos();
            Console.WriteLine("Bienvenido");
            Console.WriteLine("Por favor, ingrese los siguientes datos: ");
            objdatos.pedir();
            objdatos.devolver();
        }
    }
}
