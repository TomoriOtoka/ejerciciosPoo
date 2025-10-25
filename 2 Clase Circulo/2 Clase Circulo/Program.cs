namespace _2_Clase_Circulo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circulo circulo = new Circulo(12);

            Console.WriteLine(circulo.CalcularArea());
            Console.WriteLine(circulo.CalcularPerimetro());


        }

        public class Circulo
        {
            public double Radio { get; set; }

            public Circulo(double radio)
            {
                Radio = radio;
            }

            public double CalcularArea()
            {
                double area = Math.PI * Math.Pow(Radio, 2);

                return area;
            }

            public double CalcularPerimetro()
            {
                double perimetro = Radio * Math.PI * 2;

                return perimetro;
            }
        }
    }
}

    
