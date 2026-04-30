using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista L=new Lista();
            string nuevaVentana;
            int op;

            do
            {
                Console.Clear();
                Console.WriteLine("1. Abrir nueva ventana");
                Console.WriteLine("2. Mostrar ventana actual");
                Console.WriteLine("3. Avanzar Ventana");
                Console.WriteLine("4. Regresar Ventana");
                Console.WriteLine("5. Motrar todas las ventanas");
                Console.WriteLine("6. Cerrar Ventana");
                op=int.Parse(Console.ReadLine());


                switch (op)
                {
                    case 1:
                        Console.WriteLine("abre nueva");
                        nuevaVentana=Console.ReadLine();
                        L.IngrearVentana(nuevaVentana);
                        Console.WriteLine("ventana añadida");
                        break;
                    case 2:
                        L.MostrarActual();
                        Console.WriteLine();
                        break;
                    case 3:
                        L.AvanzarPagina();
                        Console.WriteLine();
                        break;
                    case 4:
                        L.RegresarPagina();
                        Console.WriteLine();
                        break;
                    case 5:
                        Console.WriteLine();
                        L.Mostrar();
                        break;
                    case 6:
                        Console.WriteLine();
                        L.CerrarVentana();
                        break;
                    default:
                        break;
                }
                Console.ReadKey();
            }
            while (op!=0);
        }
    }
}
