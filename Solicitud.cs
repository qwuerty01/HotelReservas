using System;
using System.Collections.Generic;

namespace HotelReservas
{
    public class Solicitud
    {
        public int Id { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaSalida { get; set; }
        public Cliente Cliente { get; set; }
        public Trabajador Trabajador { get; set; }
        public Alojamiento Alojamiento { get; set; }
        public List<ServicioComplementario> Servicios { get; set; }
        public Cobro Cobro { get; set; }

        public Solicitud(int id, DateTime fechaIngreso, DateTime fechaSalida, Cliente cliente, Trabajador trabajador, Alojamiento alojamiento)
        {
            Id = id;
            FechaIngreso = fechaIngreso;
            FechaSalida = fechaSalida;
            Cliente = cliente;
            Trabajador = trabajador;
            Alojamiento = alojamiento;
            Servicios = new List<ServicioComplementario>();
        }

        public void AgregarServicio(ServicioComplementario servicio)
        {
            Servicios.Add(servicio);
        }

        public void GenerarCobro(int idCobro)
        {
            int noches = (FechaSalida - FechaIngreso).Days;
            double total = Alojamiento.CostoPorNoche * noches;
            foreach (ServicioComplementario servicio in Servicios)
            {
                total = total + servicio.Costo;
            }
            Cobro = new Cobro(idCobro, total);
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("=== Solicitud " + Id + " ===");
            Console.WriteLine("Ingreso: " + FechaIngreso.ToString("dd/MM/yyyy") + " - Salida: " + FechaSalida.ToString("dd/MM/yyyy"));
            Cliente.MostrarInformacion();
            Trabajador.MostrarInformacion();
            Alojamiento.MostrarInformacion();
            Console.WriteLine("Servicios solicitados:");
            foreach (ServicioComplementario servicio in Servicios)
            {
                servicio.MostrarInformacion();
            }
            if (Cobro != null)
            {
                Cobro.MostrarInformacion();
            }
        }
    }
}
