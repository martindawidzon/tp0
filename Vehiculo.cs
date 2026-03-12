public class Vehiculo
 {
    private double km;
    private int bateria;
    private string tipo;
    private int id;

   public Vehiculo(string tipo, int id)
   {
    this.km = 0;
    this.bateria = 100;
    this.tipo = tipo;
    this.id = id;
   }

   public void RealizarViaje(double km)
{
    this.km += km;

    if(this.tipo == "Bicicleta")
    {
        this.bateria -= Convert.ToInt32(km * 0.8);
    }
    else if (this.tipo == "Monopatin")
    {
        this.bateria -= Convert.ToInt32(km * 1.5);
    }
}
   public int getBateria()
   {
    return this.bateria;
   }
   public double getKM()
   {
    return this.km;
   }
   public void CargarBateria()
   {
     this.bateria = 100;
   }
   public int getID()
   {
    return this.id;
   }
 }