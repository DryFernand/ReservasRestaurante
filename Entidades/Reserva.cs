using System;
using System.Text.Json.Serialization;

namespace ReservasRestaurante.Entidades
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EstadoReserva
    {
        Activa,
        Cancelada
    }

    public class Reserva : Entidad
    {
        public const string FormatoFecha = "dd/MM/yyyy HH:mm";
        public const int DuracionHoras = 2;

        public int Id { get; internal set; }
        public Cliente Cliente { get; }
        public Mesa Mesa { get; private set; }
        public DateTime Fecha { get; private set; }
        public int Personas { get; private set; }
        public EstadoReserva Estado { get; private set; }

        public bool EstaActiva
        {
            get { return Estado == EstadoReserva.Activa; }
        }

        public Reserva(Cliente cliente, Mesa mesa, DateTime fecha, int personas)
        {
            Cliente = cliente ?? throw new ArgumentException("La reserva necesita un cliente.");
            Estado = EstadoReserva.Activa;
            Reprogramar(mesa, fecha, personas);
        }

        [JsonConstructor]
        public Reserva(int id, Cliente cliente, Mesa mesa, DateTime fecha, int personas, EstadoReserva estado)
        {
            Id = id;
            Cliente = cliente;
            Mesa = mesa;
            Fecha = fecha;
            Personas = personas;
            Estado = estado;
        }

        public void Reprogramar(Mesa mesa, DateTime fecha, int personas)
        {
            if (!EstaActiva)
                throw new InvalidOperationException("No se puede modificar una reserva cancelada.");
            if (mesa == null)
                throw new ArgumentException("La reserva necesita una mesa.");
            if (personas < 1 || personas > mesa.Capacidad)
                throw new ArgumentException($"La mesa {mesa.Numero} admite de 1 a {mesa.Capacidad} personas.");
            if (fecha <= DateTime.Now)
                throw new ArgumentException("La fecha debe ser futura.");

            Mesa = mesa;
            Fecha = fecha;
            Personas = personas;
        }

        public void Cancelar()
        {
            if (!EstaActiva)
                throw new InvalidOperationException("La reserva ya está cancelada.");
            Estado = EstadoReserva.Cancelada;
        }

        public override string Clave
        {
            get { return Id.ToString(); }
        }

        public override string Descripcion()
        {
            return $"Reserva #{Id} · {Fecha.ToString(FormatoFecha)} · Mesa {Mesa.Numero} · {Cliente.Nombre}";
        }
    }
}
