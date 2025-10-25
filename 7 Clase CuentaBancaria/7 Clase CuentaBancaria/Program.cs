namespace _7_Clase_CuentaBancaria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria hola = new CuentaBancaria(100, "Yo");

            hola.Depositar(100);
            hola.MostrarSaldo();
            hola.Retirar(100);
            hola.MostrarSaldo();
        }

        public class CuentaBancaria
        {
            public int Saldo { get; set; }
            public string Titular { get; set; }

            public CuentaBancaria(int saldo, string titular)
            {
                Saldo = saldo;
                Titular = titular;
            }

            public int Depositar(int cantidad)
            {
                return Saldo += cantidad;
            }

            public int Retirar(int cantidad)
            {
                return Saldo -= cantidad;
            }

            public void MostrarSaldo()
            {
                Console.WriteLine(Saldo);
            }
        }
    }
}
