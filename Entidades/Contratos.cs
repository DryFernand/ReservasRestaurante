using System;

namespace ReservasRestaurante.Entidades
{
    // Objetos que viajan entre el cliente de escritorio y la API.
    public record SolicitudReserva(string Cedula, int Mesa, DateTime Fecha, int Personas);

    public record Resumen(int Mesas, int Clientes, int ReservasHoy, int ReservasActivas);
}
