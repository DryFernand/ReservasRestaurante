using System;
using System.Collections.Generic;
using System.Linq;
using ReservasRestaurante.Datos;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Negocio
{
    // Reglas del negocio.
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

        public Resumen ObtenerResumen()
        {
            return new Resumen(mesas.Contar(), clientes.Contar(),
                               reservas.ContarActivas(DateTime.Today), reservas.ContarActivas(null));
        }

        public List<Mesa> ListarMesas()
        {
            return mesas.ObtenerTodos();
        }

        public void AgregarMesa(Mesa mesa)
        {
            if (mesas.ObtenerPorClave(mesa.Numero) != null)
                throw new InvalidOperationException("Ya existe una mesa con ese número.");
            mesas.Insertar(mesa);
        }

        public void ModificarMesa(int numero, int capacidad, string ubicacion)
        {
            Mesa mesa = ObtenerMesa(numero);
            int maximo = reservas.MaximoPersonasActivas(numero);
            if (maximo > capacidad)
                throw new InvalidOperationException($"La mesa tiene una reserva activa de {maximo} personas. Capacidad no válida.");

            mesa.Ubicacion = ubicacion;
            mesa.Capacidad = capacidad;
            mesas.Actualizar(mesa);
        }

        public void EliminarMesa(int numero)
        {
            ObtenerMesa(numero);
            if (reservas.ExisteActivaDeMesa(numero))
                throw new InvalidOperationException("La mesa tiene reservas activas. Cancélelas primero.");
            mesas.Eliminar(numero);
        }

        public List<Cliente> ListarClientes()
        {
            return clientes.ObtenerTodos();
        }

        public void AgregarCliente(Cliente cliente)
        {
            if (clientes.ObtenerPorClave(cliente.Cedula) != null)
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
            if (reservas.ExisteActivaDeCliente(cedula))
                throw new InvalidOperationException("El cliente tiene reservas activas. Cancélelas primero.");
            clientes.Eliminar(cedula);
        }

        public List<Reserva> BuscarReservas(DateTime? dia, EstadoReserva? estado)
        {
            return reservas.ObtenerFiltradas(dia, estado);
        }

        public Reserva CrearReserva(string cedula, int numeroMesa, DateTime fecha, int personas)
        {
            Cliente cliente = ObtenerCliente(cedula);
            Mesa mesa = ObtenerMesa(numeroMesa);
            Reserva reserva = new Reserva(cliente, mesa, fecha, personas);
            ValidarDisponibilidad(mesa, fecha, 0);
            reservas.Insertar(reserva);
            return reserva;
        }

        public Reserva CrearReserva(SolicitudReserva solicitud)
        {
            return CrearReserva(solicitud.Cedula, solicitud.Mesa, solicitud.Fecha, solicitud.Personas);
        }

        public void ModificarReserva(int id, SolicitudReserva solicitud)
        {
            Reserva reserva = ObtenerReserva(id);
            Mesa mesa = ObtenerMesa(solicitud.Mesa);
            reserva.Reprogramar(mesa, solicitud.Fecha, solicitud.Personas);
            ValidarDisponibilidad(mesa, solicitud.Fecha, id);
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

        public List<Mesa> MesasDisponibles(DateTime fecha, int personas)
        {
            return MesasDisponibles(fecha, personas, 0);
        }

        public List<Mesa> MesasDisponibles(DateTime fecha, int personas, int ignorarReserva)
        {
            HashSet<int> ocupadas = reservas.MesasOcupadas(fecha, ignorarReserva);
            return mesas.ObtenerConCapacidad(personas).Where(m => !ocupadas.Contains(m.Numero)).ToList();
        }

        private void ValidarDisponibilidad(Mesa mesa, DateTime fecha, int ignorarReserva)
        {
            if (reservas.MesasOcupadas(fecha, ignorarReserva).Contains(mesa.Numero))
                throw new InvalidOperationException(
                    $"La mesa {mesa.Numero} ya está reservada dentro de las {Reserva.DuracionHoras} horas de ese horario.");
        }

        private Mesa ObtenerMesa(int numero)
        {
            return mesas.ObtenerPorClave(numero) ?? throw new InvalidOperationException("No existe esa mesa.");
        }

        private Cliente ObtenerCliente(string cedula)
        {
            return clientes.ObtenerPorClave(cedula) ?? throw new InvalidOperationException("No existe ese cliente.");
        }

        private Reserva ObtenerReserva(int id)
        {
            return reservas.ObtenerPorClave(id) ?? throw new InvalidOperationException("No existe esa reserva.");
        }
    }
}
