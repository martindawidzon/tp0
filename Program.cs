namespace tp0;

class Program
{
    static void Main(string[] args)
    {
        int opcion;
        Estacionamiento estacionamiento = new Estacionamiento();
       do{
            Console.WriteLine("Seleccione una opcion:");
            Console.WriteLine("1. Dar de alta un vehiculo");
            Console.WriteLine("2. listar vehículos disponibles para alquilar");
            Console.WriteLine("3. simular un viaje");
            Console.WriteLine("4. cargar batería de toda la flota");
            Console.WriteLine("5. Salir");
            opcion = int.Parse(Console.ReadLine());
            if(opcion > 5 || opcion < 1){
                System.Console.WriteLine("Error, opcion no valida.");
            }
           else if(opcion == 2)
            {
                listarVehiculos(estacionamiento.ActualizarDisponibilidad());
            }
            else if( opcion == 4)
            {
                estacionamiento.cargaMasiva();
            }
            else if (opcion == 1)
            {
                int id;
                string tipo;
                Console.WriteLine("Ingrese el id del nuevo vehiculo");
                id = int.Parse(Console.ReadLine());
                do
                {
                Console.WriteLine("Ingrese el tipo de vehiculo (Monopatin o Bicicleta)");
                tipo = Console.ReadLine();
                }while (tipo != "Bicicleta" && tipo != "Monopatin");

                Vehiculo vehiculo = new Vehiculo(tipo, id);
                estacionamiento.AgregarVehiculo(vehiculo);
            }
            else if (opcion == 3)
            {
                int id;
                int km;
                Vehiculo vehiculo;
                Console.WriteLine("escriba el id del vehiculo");
                id = int.Parse(Console.ReadLine());
                Console.WriteLine("escriba cuantos km quiere recorrer");
                km = int.Parse(Console.ReadLine());

                vehiculo = estacionamiento.buscarVehiculoPorID(id);

                estacionamiento.seleccionarVehiculoViaje(vehiculo, km);
            }
        }while (opcion != 5);
    }
    static private void listarVehiculos(List<Vehiculo> lista)
    {
        foreach(Vehiculo vehiculo in lista)
        {
            Console.WriteLine(vehiculo.getID());
        }
    }
}
