namespace _1_Clase_Persona
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Persona persona = new Persona("Bridget", 19, "Guayaquil");

           persona.Saludar();
        }

        public class Persona
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public string Ciudad { get; set; }

            public Persona(string nombre, int edad, string ciudad)
            {
                Nombre = nombre;
                Edad = edad;
                Ciudad = ciudad;    
            }

            public void Saludar()
            {
                Console.WriteLine("Hola, mi nombre es " + Nombre + " y tengo " + Edad + " años");
            }
        }
    }
}
