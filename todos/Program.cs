using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace todos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int numero1, numero2, suma;
            Console.WriteLine("Ingrese el primer número:");
            numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el primer numero");
            numero2 = int.Parse(Console.ReadLine());
            suma = numero1 + numero2;
            Console.WriteLine("La suma es: "+ suma);33

            double radio, area;
            Console.WriteLine("Ingrese el radio");
            radio = Convert.ToDouble(Console.ReadLine());
            area = Math.PI * Math.Pow(radio, 2);
            Console.WriteLine("El area es " + area.ToString("F2"));
            

            int a = 5;

            int b = 10;
            a = a + b;
            b = a - b;
            a = a - b;
            Console.WriteLine(a);
            Console.WriteLine(b);
           
            double nota1, nota2, nota3, promedio;
            Console.WriteLine("Ingrese la primera nota:");
            nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la segunda nota:");
            nota2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la tercera nota");
            nota3 = Convert.ToDouble(Console.ReadLine());

            promedio = (nota1 + nota2 + nota3) / 3;
            Console.WriteLine("El promedio es: " + promedio.ToString("F2"));

            
            double celsius, fahrenheit;
            Console.WriteLine("Ingrese la temperatura fahrenheit:");
            fahrenheit = Convert.ToDouble(Console.ReadLine());
            celsius = (fahrenheit - 32) * 5 / 9;
            Console.WriteLine("La tenperatura en celsius es  " + celsius.ToString(  "f2") );



        }
    }
}
