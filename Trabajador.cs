using System;

namespace HotelReservas
{
    public class Trabajador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }

        public Trabajador(int id, string nombre, string cargo)
        {
            Id = id;
            Nombre = nombre;
            Cargo = cargo;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Trabajador " + Id + ": " + Nombre + " - " + Cargo);
        }
    }
}
