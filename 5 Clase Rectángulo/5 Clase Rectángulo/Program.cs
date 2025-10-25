namespace _5_Clase_Rectángulo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangulo rectangulo = new Rectangulo(15, 10);

            Console.WriteLine(rectangulo.CalcularArea());
            Console.WriteLine(rectangulo.CalcularPerimetro());

            rectangulo.MostrarDatos();

        }

        public class Rectangulo
        {
            public double Base { get; set; }
            public double Altura { get; set; }

            public Rectangulo(double @base, double altura)
            {
                Base = @base;
                Altura = altura;
            }

            public double CalcularArea()
            {
                return Base * Altura;
            }

            public double CalcularPerimetro()
            {
                return 2 * (Base + Altura);
            }

            public void MostrarDatos()
            {
                Console.WriteLine(Base);
                Console.WriteLine(Altura);
            }
        }

    }
}
