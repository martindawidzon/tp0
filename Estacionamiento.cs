public class Estacionamiento
{
  private List<Vehiculo> Vehiculos = new List<Vehiculo>();
  private List<Vehiculo> VehiculosDisponibles = new List<Vehiculo>();


  public void AgregarVehiculo(Vehiculo vehiculo)
  {
    Vehiculos.Add(vehiculo);
    if(vehiculo.getKM() < 500 && vehiculo.getBateria() > 20)
    {
      VehiculosDisponibles.Add(vehiculo);
    }
  }
   public void cargaMasiva()
    {
        foreach(Vehiculo vehiculo in Vehiculos)
        {
           vehiculo.CargarBateria();
        }
    }
  public List<Vehiculo> getVehiculosDispo()
  {
    return this.VehiculosDisponibles;
  }
  public List<Vehiculo> getVehiculos()
  {
    return this.Vehiculos;
  }
  public List<Vehiculo> ActualizarDisponibilidad()
{
    VehiculosDisponibles.Clear();

    foreach (Vehiculo vehiculo in Vehiculos)
    {
        if (vehiculo.getKM() < 500 && vehiculo.getBateria() > 20)
        {
            VehiculosDisponibles.Add(vehiculo);
        }
    }
    return VehiculosDisponibles;
}
  public void seleccionarVehiculoViaje(Vehiculo vehiculo, double km)
{
    int i = 0;

    while (i < VehiculosDisponibles.Count && vehiculo != VehiculosDisponibles[i])
    {
        i++;
    }

    if (i < VehiculosDisponibles.Count)
    {
        vehiculo.RealizarViaje(km);
        ActualizarDisponibilidad();
    }
    else
    {
        Console.WriteLine("Ese vehiculo no esta disponible, elegi otro");
    }
}
  public Vehiculo buscarVehiculoPorID(int id)
{
    int i = 0;

    while (i < Vehiculos.Count)
    {
        if (Vehiculos[i].getID() == id)
        {
            return Vehiculos[i];
        }
        i++;
    }

    return null;
}
}