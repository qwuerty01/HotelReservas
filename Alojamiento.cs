using System;

namespace HotelReservas
{
    public class Alojamiento
    {
        public int Id { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public double CostoPorNoche { get; set; }

        public Alojamiento(int id, string categoria, string descripcion, double costoPorNoche)
        {
            Id = id;
            Categoria = categoria;
            Descripcion = descripcion;
            CostoPorNoche = costoPorNoche;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Alojamiento " + Id + ": " + Categoria + " - " + Descripcion + " - $" + CostoPorNoche + "/noche");
        }
    }
}
