using System;
using System.Collections.Generic;

namespace HotelReservas
{
    public class Hotel
    {
        public string Nombre { get; set; }
        public List<Cliente> Clientes { get; set; }
        public List<Trabajador> Trabajadores { get; set; }
        public List<Alojamiento> Alojamientos { get; set; }
        public List<ServicioComplementario> Servicios { get; set; }
        public List<Solicitud> Solicitudes { get; set; }

        public Hotel(string nombre)
        {
            Nombre = nombre;
            Clientes = new List<Cliente>();
            Trabajadores = new List<Trabajador>();
            Alojamientos = new List<Alojamiento>();
            Servicios = new List<ServicioComplementario>();
            Solicitudes = new List<Solicitud>();
        }

        public void RegistrarCliente(Cliente cliente)
        {
            Clientes.Add(cliente);
        }

        public void RegistrarTrabajador(Trabajador trabajador)
        {
            Trabajadores.Add(trabajador);
        }

        public void RegistrarAlojamiento(Alojamiento alojamiento)
        {
            Alojamientos.Add(alojamiento);
        }

        public void RegistrarServicio(ServicioComplementario servicio)
        {
            Servicios.Add(servicio);
        }

        public void RegistrarSolicitud(Solicitud solicitud)
        {
            Solicitudes.Add(solicitud);
        }

        public void MostrarSolicitudes()
        {
            Console.WriteLine("Hotel: " + Nombre);
            Console.WriteLine("Total de solicitudes: " + Solicitudes.Count);
            Console.WriteLine();
            foreach (Solicitud solicitud in Solicitudes)
            {
                solicitud.MostrarInformacion();
                Console.WriteLine();
            }
        }
    }
}
