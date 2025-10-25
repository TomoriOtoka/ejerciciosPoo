using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace _8_Clase_Vehículo_y_Auto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Auto nissan = new Auto("Nissan", "1");

            nissan.Acelerar();
        }

        public class Vehiculo
        {
            public string Marca { get; set; }
            public string Modelo { get; set; }

            public Vehiculo(string marca, string modelo)
            {
                Marca = marca;
                Modelo = modelo;
            }
        }

        public class Auto : Vehiculo
        {
            public Auto(string marca, string modelo)
               : base(marca, modelo) {}

            public void Acelerar()
            {
                Console.WriteLine("El auto " + Marca + " esta acelerando");
            }

        }
    }
}
