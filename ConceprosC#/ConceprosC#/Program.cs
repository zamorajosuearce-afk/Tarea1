namespace Conceptos
{
    class Program
    {
        static void Main(string[] args) // Main es donde se ejecuta el código principal
        {
        }


        public class Vehiculo
        {
            protected int Precio;

            public Vehiculo(int precio)
            {
                Precio = precio;
            }

            protected virtual int CalcularPrecioImpuestos(int impuesto)
            {
                int nuevoPrecio = Precio + impuesto;
                return nuevoPrecio;
            }

            public void MostrarInformacio(int impuesto)
            {
                int nuevoPrecio = CalcularPrecioImpuestos(impuesto);
                Console.WriteLine("El precio con impuestos incluidos es: " + nuevoPrecio);
            }
        }

        public class VehiculoTerrestre : Vehiculo
        {
            public VehiculoTerrestre(int precio) : base(precio)
            {
            }
        }

        public class VehiculoAereo : Vehiculo
        {
            public VehiculoAereo (int precio) : base(precio)
            {
            }
            protected override int CalcularPrecioImpuestos(int impuesto)
            {
                int nuevoPrecio = Precio + impuesto * 2;
                return nuevoPrecio;
            }

        }

        public class Carro : VehiculoTerrestre
        {
            public Carro(int precio) : base(precio)
            {
            }
            public void Estacionar(int impuesto)
            {
                Console.WriteLine("El carro se estacionó");
            }

        }

        public class Moto : VehiculoTerrestre
        {
            public Moto(int precio) : base(precio)
            {
            }
            public void Caballito(int impuesto)
            {
                Console.WriteLine("La moto hace un caballito");
            }

            protected override int CalcularPrecioImpuestos(int impuesto)
            {
                int nuevoPrecio = Precio + impuesto / 2;
                return nuevoPrecio;
            }

        }

        public class Avion : VehiculoAereo
        {
            public Avion(int precio) : base(precio)
            {
            }
            public void Aterrizar(int impuesto)
            {
                Console.WriteLine("El avión se Aterrizó");
            }

        }

        public class Helicoptero : VehiculoAereo
        {
            public Helicoptero(int precio) : base(precio)
            {
            }
            public void Estatico(int impuesto)
            {
                Console.WriteLine("El Helicoptero está estatico");
            }

        }
    }
}
