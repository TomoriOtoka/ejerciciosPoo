namespace _10_Polimorfismo_con_animales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Gato gato = new Gato();
            Perro perro = new Perro();

            gato.HacerSonido();
            perro.HacerSonido();
        }

        public abstract class Animal
        {
            public abstract void HacerSonido();
        }

        public class Gato : Animal
        {
            public override void HacerSonido()
            {
                Console.WriteLine("Miau");
            }
        }

        public class Perro : Animal
        {
            public override void HacerSonido()
            {
                Console.WriteLine("Guau");
            }
        }
    }
}
