using System;

namespace HotelReservas
{
    class Program
    {
        static void Main(string[] args)
        {
            Hotel hotel = new Hotel("Hotel Central");

            Cliente cliente1 = new Cliente(1, "Ana Gomez", "1098765432", "3001234567");
            Cliente cliente2 = new Cliente(2, "Luis Perez", "1102233445", "3119876543");
            hotel.RegistrarCliente(cliente1);
            hotel.RegistrarCliente(cliente2);

            Trabajador trabajador1 = new Trabajador(1, "Carlos Ruiz", "Recepcionista");
            hotel.RegistrarTrabajador(trabajador1);

            Alojamiento suite = new Alojamiento(1, "Suite", "Habitacion de lujo con vista", 250000);
            Alojamiento estandar = new Alojamiento(2, "Estandar", "Habitacion sencilla", 120000);
            hotel.RegistrarAlojamiento(suite);
            hotel.RegistrarAlojamiento(estandar);

            ServicioComplementario spa = new ServicioComplementario(1, "Spa", 80000);
            ServicioComplementario restaurante = new ServicioComplementario(2, "Restaurante", 50000);
            ServicioComplementario lavanderia = new ServicioComplementario(3, "Lavanderia", 30000);
            hotel.RegistrarServicio(spa);
            hotel.RegistrarServicio(restaurante);
            hotel.RegistrarServicio(lavanderia);

            Solicitud solicitud1 = new Solicitud(1, new DateTime(2026, 5, 20), new DateTime(2026, 5, 23), cliente1, trabajador1, suite);
            solicitud1.AgregarServicio(spa);
            solicitud1.AgregarServicio(restaurante);
            solicitud1.GenerarCobro(1);
            hotel.RegistrarSolicitud(solicitud1);

            Solicitud solicitud2 = new Solicitud(2, new DateTime(2026, 5, 21), new DateTime(2026, 5, 22), cliente2, trabajador1, estandar);
            solicitud2.AgregarServicio(restaurante);
            solicitud2.AgregarServicio(lavanderia);
            solicitud2.GenerarCobro(2);
            hotel.RegistrarSolicitud(solicitud2);

            hotel.MostrarSolicitudes();
        }
    }
}
