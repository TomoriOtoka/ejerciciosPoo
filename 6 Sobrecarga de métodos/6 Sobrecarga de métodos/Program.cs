using System.Runtime.InteropServices;

namespace _6_Sobrecarga_de_métodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculadora c = new Calculadora();

            Console.WriteLine(c.Sumar(1, 2));

            Console.WriteLine(c.Sumar(2.3, 3.2));

            Console.WriteLine(c.Sumar(1, 2, 3));
        }

        public class Calculadora
        {
            public int Sumar(int a, int b, int c)
            {
                return a + b + c;
            }

            public double Sumar(double a, double b)
            {
                return a + b;
            }

            public int Sumar(int a, int b)
            {
                return a + b;
            }
        }
    }
}
