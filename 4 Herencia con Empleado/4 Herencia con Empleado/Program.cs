namespace _4_Herencia_con_Empleado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Gerente gerente = new Gerente("Rene", 500, 100);

            Console.WriteLine(gerente.CalcularSalarioTotal()); 
        }

        public class Empleado
        {
            public string Nombre { get; set; }

            public int Salario { get; set; }

            public Empleado(string nombre, int salario)
            {
                Nombre = nombre;
                Salario = salario;
            }
        }

        class Gerente : Empleado
        {
            public int Bono { get; set; }
            public Gerente(string nombre, int salario, int bono)
                : base(nombre, salario)
            {
                Bono = bono;
            }

            public int CalcularSalarioTotal()
            {
                return Bono + Salario;
            }
        }
    }
}
