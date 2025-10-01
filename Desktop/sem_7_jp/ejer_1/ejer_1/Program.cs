using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_1
{
    class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int positivos = 0;
            int negativos = 0;
            int ceros = 0;
            Console.WriteLine("Ingrese números enteros (999 para terminar):");
            Console.Write("Número: ");
            numero = int.Parse(Console.ReadLine());
            while (numero != 999)
            {
                if (numero > 0)
                {
                    positivos++;
                }
                else if (numero < 0)
                {
                    negativos++;
                }
                else
                {
                    ceros++;
                }
                Console.Write("Número: ");
                numero = int.Parse(Console.ReadLine());

            }
            Console.WriteLine("\nResumen de resultados:");
            Console.WriteLine($"Números positivos: {positivos}");
            Console.WriteLine($"Números negativos: {negativos}");
            Console.WriteLine($"Ceros: {ceros}");

        }
    }
}
