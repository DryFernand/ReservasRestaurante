using System;
using System.Collections.Generic;
using System.Linq;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Servicios
{
    public class Restaurante
    {
        private readonly List<Mesa> mesas = new List<Mesa>();
        private readonly List<Cliente> clientes = new List<Cliente>();
        private readonly List<Reserva> reservas = new List<Reserva>();
        private int siguienteIdReserva = 1;

        public int CantidadMesas
        {
            get { return mesas.Count; }
        }

        public int CantidadClientes
        {
            get { return clientes.Count; }
        }

        public Mesa BuscarMesa(int numero)
        {
            return mesas.FirstOrDefault(m => m.Numero == numero);
        }

        public List<Mesa> BuscarMesas(Func<Mesa, bool> criterio)
        {
            return mesas.Where(criterio).OrderBy(m => m.Numero).ToList();
        }

        public void AgregarMesa(Mesa mesa)
        {
            if (BuscarMesa(mesa.Numero) != null)
                throw new InvalidOperationException("Ya existe una mesa con ese número.");
            mesas.Add(mesa);
        }

        public void ModificarMesa(int numero, int capacidad, string ubicacion)
        {
            Mesa mesa = ObtenerMesa(numero);
            Reserva conflicto = reservas.FirstOrDefault(r => r.EstaActiva && r.Mesa == mesa && r.Personas > capacidad);
            if (conflicto != null)
                throw new InvalidOperationException($"La reserva #{conflicto.Id} tiene {conflicto.Personas} personas. Capacidad no válida.");

            mesa.Ubicacion = ubicacion;
            mesa.Capacidad = capacidad;
        }

        public void EliminarMesa(int numero)
        {
            Mesa mesa = ObtenerMesa(numero);
            if (reservas.Any(r => r.EstaActiva && r.Mesa == mesa))
                throw new InvalidOperationException("La mesa tiene reservas activas. Cancélelas primero.");
            mesas.Remove(mesa);
        }

        public Cliente BuscarCliente(string cedula)
        {
            return clientes.FirstOrDefault(c => c.Cedula == cedula);
        }

        public List<Cliente> BuscarClientes(Func<Cliente, bool> criterio)
        {
            return clientes.Where(criterio).OrderBy(c => c.Nombre).ToList();
        }

        public void AgregarCliente(Cliente cliente)
        {
            if (BuscarCliente(cliente.Cedula) != null)
                throw new InvalidOperationException("Ya existe un cliente con esa cédula.");
            clientes.Add(cliente);
        }

        public void ModificarCliente(string cedula, string nombre, string telefono)
        {
            Cliente cliente = ObtenerCliente(cedula);
            cliente.Nombre = nombre;
            cliente.Telefono = telefono;
        }

        public void EliminarCliente(string cedula)
        {
            Cliente cliente = ObtenerCliente(cedula);
            if (reservas.Any(r => r.EstaActiva && r.Cliente == cliente))
                throw new InvalidOperationException("El cliente tiene reservas activas. Cancélelas primero.");
            clientes.Remove(cliente);
        }

        public Reserva BuscarReserva(int id)
        {
            return reservas.FirstOrDefault(r => r.Id == id);
        }

        public List<Reserva> BuscarReservas(Func<Reserva, bool> criterio)
        {
            return reservas.Where(criterio).OrderBy(r => r.Fecha).ToList();
        }

        public Reserva CrearReserva(string cedula, int numeroMesa, DateTime fecha, int personas)
        {
            Cliente cliente = ObtenerCliente(cedula);
            Mesa mesa = ObtenerMesa(numeroMesa);
            ValidarDisponibilidad(mesa, fecha, personas, null);

            Reserva reserva = new Reserva(siguienteIdReserva, cliente, mesa, fecha, personas);
            reservas.Add(reserva);
            siguienteIdReserva++;
            return reserva;
        }

        public void ModificarReserva(int id, int numeroMesa, DateTime fecha, int personas)
        {
            Reserva reserva = ObtenerReserva(id);
            Mesa mesa = ObtenerMesa(numeroMesa);
            ValidarDisponibilidad(mesa, fecha, personas, reserva);
            reserva.Reprogramar(mesa, fecha, personas);
        }

        public void CancelarReserva(int id)
        {
            ObtenerReserva(id).Cancelar();
        }

        public void EliminarReserva(int id)
        {
            reservas.Remove(ObtenerReserva(id));
        }

        public bool MesaDisponible(Mesa mesa, DateTime fecha, int personas, Reserva ignorar)
        {
            return mesa.Capacidad >= personas && !reservas.Any(r => r != ignorar && r.OcupaMesa(mesa, fecha));
        }

        public List<Mesa> MesasDisponibles(DateTime fecha, int personas, Reserva ignorar)
        {
            return BuscarMesas(m => MesaDisponible(m, fecha, personas, ignorar));
        }

        private void ValidarDisponibilidad(Mesa mesa, DateTime fecha, int personas, Reserva ignorar)
        {
            if (!MesaDisponible(mesa, fecha, personas, ignorar))
                throw new InvalidOperationException($"La mesa {mesa.Numero} no está disponible para esa fecha y cantidad de personas.");
        }

        private Mesa ObtenerMesa(int numero)
        {
            return BuscarMesa(numero) ?? throw new InvalidOperationException("No existe esa mesa.");
        }

        private Cliente ObtenerCliente(string cedula)
        {
            return BuscarCliente(cedula) ?? throw new InvalidOperationException("No existe ese cliente.");
        }

        private Reserva ObtenerReserva(int id)
        {
            return BuscarReserva(id) ?? throw new InvalidOperationException("No existe esa reserva.");
        }

        public void CargarDatosEjemplo()
        {
            AgregarMesa(new Mesa(1, 2, "Terraza"));
            AgregarMesa(new Mesa(2, 4, "Salón"));
            AgregarMesa(new Mesa(3, 4, "Salón"));
            AgregarMesa(new Mesa(4, 6, "Salón"));
            AgregarMesa(new Mesa(5, 8, "Privado"));

            AgregarCliente(new Cliente("00112345678", "Ana Pérez", "8095551234"));
            AgregarCliente(new Cliente("40298765432", "Luis Gómez", "8295554321"));

            CrearReserva("00112345678", 2, DateTime.Today.AddDays(1).AddHours(20), 3);
        }
    }
}
