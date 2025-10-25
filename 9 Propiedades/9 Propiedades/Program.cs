namespace _9_Propiedades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto leche = new Producto();
            Producto arroz = new Producto();

            arroz.Nombre = "Arroz";
            leche.Nombre = "Leche";
            arroz.Precio = -1;
            leche.Precio = 100;

            arroz.MostrarDatos();
            leche.MostrarDatos();
        }

        public class Producto
        {
            private string _Nombre;
            public string Nombre
            {
                get { return _Nombre; }

                set { _Nombre = value; }
            }

            private int _Precio;
            public int Precio
            {
                get { return _Precio; }
                set
                {
                    if (value >= 0)
                    {
                        _Precio = value;
                    }
                    else
                    {
                        Console.WriteLine("No se permiten precios negativos");
                        _Precio = 0;
                    }
                }
            }

            
            public void MostrarDatos()
            {
                Console.WriteLine(_Nombre + ", " + _Precio);
            }
        }
    }
}
