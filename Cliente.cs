using System;

namespace HotelReservas
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }

        public Cliente(int id, string nombre, string documento, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Documento = documento;
            Telefono = telefono;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("Cliente " + Id + ": " + Nombre + " - Doc: " + Documento + " - Tel: " + Telefono);
        }
    }
}
