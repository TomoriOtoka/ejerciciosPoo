namespace _3_Clase_Estudiante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Estudiante yo = new Estudiante("Valentino", 10, 10, 9);

            yo.MostrarDatos();
            Console.WriteLine(yo.CalcularPromedio()); 
        }

        public class Estudiante
        {
            public string Nombre { get; set; }
            public int Nota1 { get; set; }
            public int Nota2 { get; set; }
            public int Nota3 { get; set; }

            public Estudiante(string nombre, int nota1, int nota2, int nota3)
            {
                Nombre = nombre;
                Nota1 = nota1;
                Nota2 = nota2;
                Nota3 = nota3;
            }

            public double CalcularPromedio()
            {
                double suma = Nota1 + Nota2 + Nota3;
                int cantidadNotas = 3;
                double promedio = suma / cantidadNotas;
                return promedio;
            }

            public void MostrarDatos()
            {
                Console.WriteLine(Nombre);
                Console.WriteLine(Nota1);
                Console.WriteLine(Nota2);
                Console.WriteLine(Nota3);
            }
        }
    }
}
