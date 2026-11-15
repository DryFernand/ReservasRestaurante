using System;
using System.Collections.Generic;
using System.Linq;
using ReservasRestaurante.Datos;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Servicios
{
    public class Restaurante
    {
        private readonly MesaRepositorio mesas;
        private readonly ClienteRepositorio clientes;
        private readonly ReservaRepositorio reservas;

        public Restaurante(ConexionBD bd)
        {
            mesas = new MesaRepositorio(bd);
            clientes = new ClienteRepositorio(bd);
            reservas = new ReservaRepositorio(bd);
        }

        public int CantidadMesas
        {
            get { return mesas.Contar(); }
        }

        public int CantidadClientes
        {
            get { return clientes.Contar(); }
        }

        public Mesa BuscarMesa(int numero)
        {
            return mesas.ObtenerPorNumero(numero);
        }

        public List<Mesa> BuscarMesas(Func<Mesa, bool> criterio)
        {
            return mesas.ObtenerTodas().Where(criterio).ToList();
        }

        public void AgregarMesa(Mesa mesa)
        {
            if (BuscarMesa(mesa.Numero) != null)
                throw new InvalidOperationException("Ya existe una mesa con ese número.");
            mesas.Insertar(mesa);
        }

        public void ModificarMesa(int numero, int capacidad, string ubicacion)
        {
            Mesa mesa = ObtenerMesa(numero);
            Reserva conflicto = ReservasActivas().FirstOrDefault(r => r.Mesa.Numero == numero && r.Personas > capacidad);
            if (conflicto != null)
                throw new InvalidOperationException($"La reserva #{conflicto.Id} tiene {conflicto.Personas} personas. Capacidad no válida.");

            mesa.Ubicacion = ubicacion;
            mesa.Capacidad = capacidad;
            mesas.Actualizar(mesa);
        }

        public void EliminarMesa(int numero)
        {
            ObtenerMesa(numero);
            if (ReservasActivas().Any(r => r.Mesa.Numero == numero))
                throw new InvalidOperationException("La mesa tiene reservas activas. Cancélelas primero.");
            mesas.Eliminar(numero);
        }

        public Cliente BuscarCliente(string cedula)
        {
            return clientes.ObtenerPorCedula(cedula);
        }

        public List<Cliente> BuscarClientes(Func<Cliente, bool> criterio)
        {
            return clientes.ObtenerTodos().Where(criterio).ToList();
        }

        public void AgregarCliente(Cliente cliente)
        {
            if (BuscarCliente(cliente.Cedula) != null)
                throw new InvalidOperationException("Ya existe un cliente con esa cédula.");
            clientes.Insertar(cliente);
        }

        public void ModificarCliente(string cedula, string nombre, string telefono)
        {
            Cliente cliente = ObtenerCliente(cedula);
            cliente.Nombre = nombre;
            cliente.Telefono = telefono;
            clientes.Actualizar(cliente);
        }

        public void EliminarCliente(string cedula)
        {
            ObtenerCliente(cedula);
            if (ReservasActivas().Any(r => r.Cliente.Cedula == cedula))
                throw new InvalidOperationException("El cliente tiene reservas activas. Cancélelas primero.");
            clientes.Eliminar(cedula);
        }

        public Reserva BuscarReserva(int id)
        {
            return reservas.ObtenerPorId(id);
        }

        public List<Reserva> BuscarReservas(Func<Reserva, bool> criterio)
        {
            return reservas.ObtenerTodas().Where(criterio).ToList();
        }

        public Reserva CrearReserva(string cedula, int numeroMesa, DateTime fecha, int personas)
        {
            Cliente cliente = ObtenerCliente(cedula);
            Mesa mesa = ObtenerMesa(numeroMesa);
            ValidarDisponibilidad(mesa, fecha, personas, null);

            Reserva reserva = new Reserva(cliente, mesa, fecha, personas);
            reservas.Insertar(reserva);
            return reserva;
        }

        public void ModificarReserva(int id, int numeroMesa, DateTime fecha, int personas)
        {
            Reserva reserva = ObtenerReserva(id);
            Mesa mesa = ObtenerMesa(numeroMesa);
            ValidarDisponibilidad(mesa, fecha, personas, reserva);
            reserva.Reprogramar(mesa, fecha, personas);
            reservas.Actualizar(reserva);
        }

        public void CancelarReserva(int id)
        {
            Reserva reserva = ObtenerReserva(id);
            reserva.Cancelar();
            reservas.Actualizar(reserva);
        }

        public void EliminarReserva(int id)
        {
            ObtenerReserva(id);
            reservas.Eliminar(id);
        }

        public bool MesaDisponible(Mesa mesa, DateTime fecha, int personas, Reserva ignorar)
        {
            return EstaLibre(mesa, fecha, personas, ignorar, ReservasActivas());
        }

        public List<Mesa> MesasDisponibles(DateTime fecha, int personas, Reserva ignorar)
        {
            List<Reserva> activas = ReservasActivas();
            return mesas.ObtenerTodas().Where(m => EstaLibre(m, fecha, personas, ignorar, activas)).ToList();
        }

        private static bool EstaLibre(Mesa mesa, DateTime fecha, int personas, Reserva ignorar, List<Reserva> activas)
        {
            return mesa.Capacidad >= personas &&
                   !activas.Any(r => (ignorar == null || r.Id != ignorar.Id) && r.OcupaMesa(mesa, fecha));
        }

        private List<Reserva> ReservasActivas()
        {
            return reservas.ObtenerTodas().Where(r => r.EstaActiva).ToList();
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
    }
}
