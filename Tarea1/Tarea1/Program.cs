namespace Tarea1
{
    class Program // Supongamos que creamos un sistema de venta de vehiculos
    {
        static void Main(string[] args) // Main es donde se ejecuta el código principal
        {
            Carro carro1 = new Carro(100, 1500,"SWD345","Miguel"); // Esto es un objeto o instancia del objeto carro
            Moto moto1 = new Moto(80, 1000, "ALU800", "Alejandro");
            Avion avion1 = new Avion(1000, 300, "TI780", "Kevin");
            Helicoptero heli1 = new Helicoptero(950, 50, "TI950", "Joshua");


            carro1.Encender();
            moto1.Caballito();
            
        }
    }

    public class Vehiculo // Clase base de la que heredan las clases derivadas: VehiculoTerrestre y VehiculoAereo
    {
        protected int precio; // Aquí vemos los tipos de datos en los atibutos, para el precio y capacidad lo asociamos a un entero 
                              // para la matricula y el dueño lo asociamos a una cadena de caracteres y un bool para saber si se vendió o no
        protected string matricula; 
        protected string duenio;

        protected void Consultar() // Este es un metodo sin parametros que sirve para consultar la información del vehiculo
                                   // De nuevo vemos encapsulasión
        {
            Console.WriteLine ($"El precio del vehiculo es {precio}, con matricula {matricula} y propiedad de {duenio}");
        }

        public int CalcularImmpuestos(int impuestos) // Aquí aplicamos los tipos de datos en los parametros calculando el precio según los impuestos
        {
            return precio + impuestos;
        }

        public virtual void Encender() // Estos son metodos modificables con el modificador de metodo virtual por las clases derivadas
        {
            Console.WriteLine("El vehiculo está encendido");
        }
        public virtual void Apagar() // Estos son metodos modificables con el modificador de metodo virtual por las clases derivadas
        {
            Console.WriteLine("El vehiculo está apagado");
        }

       
    }


    public class VehiculoTerrestre : Vehiculo // Clase base de la que heredan las clases derivadas: Carro y Moto
    {
        public int kilometraje; // A pesar de que se heredan atributos de Vehiculo, se agregan atributos propios de esta clase

        public virtual void EstacionarCalle() // Estos son metodos modificables con el modificador de metodo virtual por las clases derivadas
        {
            Console.WriteLine("El vehiculo terrestre se estacionó en la calle");
        }
    }

    public class VehiculoAereo : Vehiculo // Clase base de la que heredan las clases derivadas: Avion y Helicoptero
    {
        public int horasVuelo; // A pesar de que se heredan atributos de Vehiculo, se agregan atributos propios de esta clase

        public virtual void Volar() // Estos son metodos modificables con el modificador de metodo virtual por las clases derivadas
        {
            Console.WriteLine("El vehiculo aereo está volando");
        }
    }

    public class Carro : VehiculoTerrestre // Clase derivada de VehiculoTerrestre
    {
        public Carro(int precio, int kilometraje, string matricula, string duenio){
            precio = precio;
            kilometraje = kilometraje;
            matricula = matricula;
            duenio = duenio;
        }
        public override void Encender() // Aquí aplicamos polimorfismo modificando metodos heredados con el modificador de metodo override 
        {
            Console.WriteLine("El carro está encendido");
        }
        public override void Apagar() 
        {
            Console.WriteLine("El carro está apagado");
        }
        public override void EstacionarCalle() 
        {
            Console.WriteLine("El carro se estacionó en la calle");
        }
    }

    public class Moto : VehiculoTerrestre  // Clase derivada de VehiculoTerrestre
    {
        public Moto(int precio, int kilometraje, string matricula, string duenio)
        {
            precio = precio;
            kilometraje = kilometraje;
            matricula = matricula;
            duenio = duenio;
        }

        public override void Encender() // Aquí aplicamos polimorfismo modificando metodos heredados con el modificador de metodo override 
        {
            Console.WriteLine("La moto está encendida");
        }
        public override void Apagar()
        {
            Console.WriteLine("La moto está apagada");
        }
        public override void EstacionarCalle()
        {
            Console.WriteLine("La moto se estacionó en la calle");
        }

        public void Caballito()
        {
            Console.WriteLine("La moto hace un caballito");
        }
    }

    public class Avion : VehiculoAereo  // Clase derivada de VehiculoAereo
    {
        public Avion(int precio, int horasVuelo, string matricula, string duenio)
        {
            precio = precio;
            horasVuelo = horasVuelo;
            matricula = matricula;
            duenio = duenio;
        }
        public override void Encender() // Aquí aplicamos polimorfismo modificando metodos heredados con el modificador de metodo override 
        {
            Console.WriteLine("El avión está encendida");
        }
        public override void Apagar()
        {
            Console.WriteLine("El avión está apagada");
        }
    }
    public class Helicoptero : VehiculoAereo  // Clase derivada de VehiculoAereo
    {
        public Helicoptero(int precio, int horasVuelo, string matricula, string duenio)
        {
            precio = precio;
            horasVuelo = horasVuelo;
            matricula = matricula;
            duenio = duenio;
        }
        public override void Encender() // Aquí aplicamos polimorfismo modificando metodos heredados con el modificador de metodo override 
        {
            Console.WriteLine("El helicoptero está encendida");
        }
        public override void Apagar()
        {
            Console.WriteLine("El helicoptero está apagada");
        }

        public void EstarEstatico()
        {
            Console.WriteLine("El helicoptero se encuentra estatico en el aire");
        }
    }

    // La abstracción se encuentra en todo el proyecto: representamos lo importante y ocultamos los detalles que no son necesarios
}
