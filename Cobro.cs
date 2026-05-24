using System;

namespace HotelReservas
{
    public class Cobro
    {
        public int Id { get; set; }
        public double Total { get; set; }
        public DateTime Fecha { get; set; }

        public Cobro(int id, double total)
        {
            Id = id;
            Total = total;
            Fecha = DateTime.Now;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Cobro " + Id + ": Total $" + Total + " - Fecha: " + Fecha.ToString("dd/MM/yyyy"));
        }
    }
}
