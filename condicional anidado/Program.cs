using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace condicional_anidado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for(int i = 3; i >0 ; i--)
            {
                Console.Clear();
                Console.WriteLine("**"+i+"**");
                Console.Beep(900,600);
                Thread.Sleep(1000);
            }
            Console.WriteLine("numero de estudiantes de la evaluacion");
            int numero= int.Parse(Console.ReadLine());
            int aprobados=0;
            int desaprobados = 0;
            for (int i = 0; i < numero; i++)

            {
            Console.WriteLine("INgrese nota");
                float nota = float.Parse(Console.ReadLine());
                
                if (nota > 11.5)
                {
                    aprobados++;

                }
                else
                {
                    desaprobados++;
                }
            }
            Console.WriteLine($"el numero de aprobados es {aprobados} y el numero de desaprobados es {desaprobados}");
            
        }
        
    }
}
