using System;

namespace HotelReservas
{
    public class ServicioComplementario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Costo { get; set; }

        public ServicioComplementario(int id, string nombre, double costo)
        {
            Id = id;
            Nombre = nombre;
            Costo = costo;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Servicio " + Id + ": " + Nombre + " - $" + Costo);
        }
    }
}
