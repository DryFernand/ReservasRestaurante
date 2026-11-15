using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;
using ReservasRestaurante.Modelos;
using ReservasRestaurante.Servicios;

namespace ReservasRestaurante.Interfaz
{
    public class Menu
    {
        private readonly Restaurante restaurante;

        public Menu(Restaurante restaurante)
        {
            this.restaurante = restaurante;
        }

        public void Iniciar()
        {
            bool salir = false;
            while (!salir)
            {
                Consola.Titulo("CONTROL DE RESERVAS - RESTAURANTE");
                Console.WriteLine("1. Mesas");
                Console.WriteLine("2. Clientes");
                Console.WriteLine("3. Reservas");
                Console.WriteLine("4. Consultar disponibilidad");
                Console.WriteLine("0. Salir");

                switch (Consola.LeerEntero("Opción: ", 0, 4))
                {
                    case 1:
                        Submenu("MESAS",
                            new[] { "Agregar", "Buscar", "Modificar", "Eliminar", "Listar" },
                            new Action[] { AgregarMesa, BuscarMesas, ModificarMesa, EliminarMesa,
                                           () => MostrarMesas(restaurante.BuscarMesas(m => true)) });
                        break;
                    case 2:
                        Submenu("CLIENTES",
                            new[] { "Agregar", "Buscar", "Modificar", "Eliminar", "Listar" },
                            new Action[] { AgregarCliente, BuscarClientes, ModificarCliente, EliminarCliente,
                                           () => MostrarClientes(restaurante.BuscarClientes(c => true)) });
                        break;
                    case 3:
                        Submenu("RESERVAS",
                            new[] { "Agregar", "Buscar", "Modificar", "Cancelar", "Eliminar", "Listar" },
                            new Action[] { AgregarReserva, BuscarReservas, ModificarReserva, CancelarReserva,
                                           EliminarReserva, () => MostrarReservas(restaurante.BuscarReservas(r => true)) });
                        break;
                    case 4:
                        Ejecutar(ConsultarDisponibilidad);
                        break;
                    case 0:
                        salir = Consola.Confirmar("¿Seguro que desea salir? (s/n): ");
                        break;
                }
            }
            Console.WriteLine("Programa finalizado. ¡Hasta luego!");
        }

        private void Submenu(string titulo, string[] opciones, Action[] acciones)
        {
            while (true)
            {
                Consola.Titulo(titulo);
                for (int i = 0; i < opciones.Length; i++)
                    Console.WriteLine($"{i + 1}. {opciones[i]}");
                Console.WriteLine("0. Volver");

                int opcion = Consola.LeerEntero("Opción: ", 0, opciones.Length);
                if (opcion == 0) return;
                Ejecutar(acciones[opcion - 1]);
            }
        }

        private static void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Consola.Error(ex.Message);
            }
            catch (MySqlException ex)
            {
                Consola.Error("Error de base de datos: " + ex.Message);
            }
            catch (Exception ex)
            {
                Consola.Error("Error inesperado: " + ex.Message);
            }
        }

        private void AgregarMesa()
        {
            int numero = Consola.LeerEntero("Número de mesa: ", 1, 999);
            if (restaurante.BuscarMesa(numero) != null)
            {
                Consola.Error("Ya existe una mesa con ese número.");
                return;
            }
            int capacidad = Consola.LeerEntero($"Capacidad (1-{Mesa.CapacidadMaxima}): ", 1, Mesa.CapacidadMaxima);
            string ubicacion = Consola.LeerTexto("Ubicación (ej. Terraza, Salón): ");

            restaurante.AgregarMesa(new Mesa(numero, capacidad, ubicacion));
            Consola.Exito("Mesa agregada.");
        }

        private void BuscarMesas()
        {
            Console.WriteLine("Buscar por: 1. Número  2. Capacidad mínima  3. Ubicación");
            switch (Consola.LeerEntero("Criterio: ", 1, 3))
            {
                case 1:
                    int numero = Consola.LeerEntero("Número: ", 1, 999);
                    MostrarMesas(restaurante.BuscarMesas(m => m.Numero == numero));
                    break;
                case 2:
                    int minimo = Consola.LeerEntero("Capacidad mínima: ", 1, Mesa.CapacidadMaxima);
                    MostrarMesas(restaurante.BuscarMesas(m => m.Capacidad >= minimo));
                    break;
                case 3:
                    string texto = Consola.LeerTexto("Ubicación contiene: ");
                    MostrarMesas(restaurante.BuscarMesas(m => Contiene(m.Ubicacion, texto)));
                    break;
            }
        }

        private void ModificarMesa()
        {
            Mesa mesa = restaurante.BuscarMesa(Consola.LeerEntero("Número de mesa a modificar: ", 1, 999));
            if (mesa == null)
            {
                Consola.Error("No existe esa mesa.");
                return;
            }
            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            int capacidad = Consola.LeerEnteroOpcional($"Capacidad [{mesa.Capacidad}]: ", 1, Mesa.CapacidadMaxima, mesa.Capacidad);
            string ubicacion = Consola.LeerTextoOpcional($"Ubicación [{mesa.Ubicacion}]: ", mesa.Ubicacion);

            restaurante.ModificarMesa(mesa.Numero, capacidad, ubicacion);
            Consola.Exito("Mesa modificada.");
        }

        private void EliminarMesa()
        {
            Mesa mesa = restaurante.BuscarMesa(Consola.LeerEntero("Número de mesa a eliminar: ", 1, 999));
            if (mesa == null)
            {
                Consola.Error("No existe esa mesa.");
                return;
            }
            if (!Consola.Confirmar($"¿Eliminar la mesa {mesa.Numero}? (s/n): ")) return;

            restaurante.EliminarMesa(mesa.Numero);
            Consola.Exito("Mesa eliminada.");
        }

        private static void MostrarMesas(List<Mesa> mesas)
        {
            if (mesas.Count == 0)
            {
                Console.WriteLine("No hay mesas para mostrar.");
                return;
            }
            Console.WriteLine($"{"Mesa",-6}{"Capacidad",-11}{"Ubicación"}");
            foreach (Mesa mesa in mesas)
                Console.WriteLine(mesa);
        }

        private void AgregarCliente()
        {
            string cedula = Consola.LeerDigitos($"Cédula ({Cliente.LargoCedula} dígitos): ", Cliente.LargoCedula);
            if (restaurante.BuscarCliente(cedula) != null)
            {
                Consola.Error("Ya existe un cliente con esa cédula.");
                return;
            }
            string nombre = Consola.LeerTexto("Nombre completo: ");
            string telefono = Consola.LeerDigitos($"Teléfono ({Cliente.LargoTelefono} dígitos): ", Cliente.LargoTelefono);

            restaurante.AgregarCliente(new Cliente(cedula, nombre, telefono));
            Consola.Exito("Cliente agregado.");
        }

        private void BuscarClientes()
        {
            Console.WriteLine("Buscar por: 1. Cédula  2. Nombre  3. Teléfono");
            switch (Consola.LeerEntero("Criterio: ", 1, 3))
            {
                case 1:
                    string cedula = Consola.LeerDigitos("Cédula: ", Cliente.LargoCedula);
                    MostrarClientes(restaurante.BuscarClientes(c => c.Cedula == cedula));
                    break;
                case 2:
                    string nombre = Consola.LeerTexto("Nombre contiene: ");
                    MostrarClientes(restaurante.BuscarClientes(c => Contiene(c.Nombre, nombre)));
                    break;
                case 3:
                    string telefono = Consola.LeerTexto("Teléfono contiene: ");
                    MostrarClientes(restaurante.BuscarClientes(c => c.Telefono.Contains(telefono)));
                    break;
            }
        }

        private void ModificarCliente()
        {
            Cliente cliente = restaurante.BuscarCliente(Consola.LeerDigitos("Cédula del cliente a modificar: ", Cliente.LargoCedula));
            if (cliente == null)
            {
                Consola.Error("No existe ese cliente.");
                return;
            }
            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            string nombre = Consola.LeerTextoOpcional($"Nombre [{cliente.Nombre}]: ", cliente.Nombre);
            string telefono = Consola.LeerDigitos($"Teléfono [{cliente.Telefono}]: ", Cliente.LargoTelefono, cliente.Telefono);

            restaurante.ModificarCliente(cliente.Cedula, nombre, telefono);
            Consola.Exito("Cliente modificado.");
        }

        private void EliminarCliente()
        {
            Cliente cliente = restaurante.BuscarCliente(Consola.LeerDigitos("Cédula del cliente a eliminar: ", Cliente.LargoCedula));
            if (cliente == null)
            {
                Consola.Error("No existe ese cliente.");
                return;
            }
            if (!Consola.Confirmar($"¿Eliminar a {cliente.Nombre}? (s/n): ")) return;

            restaurante.EliminarCliente(cliente.Cedula);
            Consola.Exito("Cliente eliminado.");
        }

        private static void MostrarClientes(List<Cliente> clientes)
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes para mostrar.");
                return;
            }
            Console.WriteLine($"{"Cédula",-13}{"Teléfono",-12}{"Nombre"}");
            foreach (Cliente cliente in clientes)
                Console.WriteLine(cliente);
        }

        private void AgregarReserva()
        {
            if (restaurante.CantidadClientes == 0 || restaurante.CantidadMesas == 0)
            {
                Consola.Error("Debe existir al menos un cliente y una mesa.");
                return;
            }
            Cliente cliente = restaurante.BuscarCliente(Consola.LeerDigitos("Cédula del cliente: ", Cliente.LargoCedula));
            if (cliente == null)
            {
                Consola.Error("No existe ese cliente. Regístrelo primero.");
                return;
            }
            int personas = Consola.LeerEntero($"Cantidad de personas (1-{Mesa.CapacidadMaxima}): ", 1, Mesa.CapacidadMaxima);
            DateTime fecha = Consola.LeerFecha($"Fecha y hora ({Reserva.FormatoFecha}): ");

            Mesa mesa = ElegirMesa(fecha, personas, null);
            if (mesa == null) return;

            Reserva reserva = restaurante.CrearReserva(cliente.Cedula, mesa.Numero, fecha, personas);
            Consola.Exito($"Reserva #{reserva.Id} creada para {cliente.Nombre} en la mesa {mesa.Numero}.");
        }

        private void BuscarReservas()
        {
            Console.WriteLine("Buscar por: 1. Número  2. Cédula del cliente  3. Fecha  4. Mesa  5. Estado");
            switch (Consola.LeerEntero("Criterio: ", 1, 5))
            {
                case 1:
                    int id = Consola.LeerEntero("Número de reserva: ", 1, int.MaxValue);
                    MostrarReservas(restaurante.BuscarReservas(r => r.Id == id));
                    break;
                case 2:
                    string cedula = Consola.LeerDigitos("Cédula: ", Cliente.LargoCedula);
                    MostrarReservas(restaurante.BuscarReservas(r => r.Cliente.Cedula == cedula));
                    break;
                case 3:
                    DateTime dia = Consola.LeerDia("Fecha (dd/MM/yyyy): ");
                    MostrarReservas(restaurante.BuscarReservas(r => r.Fecha.Date == dia));
                    break;
                case 4:
                    int mesa = Consola.LeerEntero("Número de mesa: ", 1, 999);
                    MostrarReservas(restaurante.BuscarReservas(r => r.Mesa.Numero == mesa));
                    break;
                case 5:
                    EstadoReserva estado = Consola.LeerEntero("1. Activa  2. Cancelada: ", 1, 2) == 1
                        ? EstadoReserva.Activa
                        : EstadoReserva.Cancelada;
                    MostrarReservas(restaurante.BuscarReservas(r => r.Estado == estado));
                    break;
            }
        }

        private void ModificarReserva()
        {
            Reserva reserva = PedirReservaActiva("Número de reserva a modificar: ");
            if (reserva == null) return;

            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            int personas = Consola.LeerEnteroOpcional($"Personas [{reserva.Personas}]: ", 1, Mesa.CapacidadMaxima, reserva.Personas);
            DateTime fecha = Consola.LeerFechaOpcional($"Fecha y hora [{reserva.Fecha.ToString(Reserva.FormatoFecha)}]: ", reserva.Fecha);

            Mesa mesa = reserva.Mesa;
            if (!restaurante.MesaDisponible(mesa, fecha, personas, reserva))
            {
                Console.WriteLine($"La mesa {mesa.Numero} ya no sirve para esos datos. Elija otra.");
                mesa = ElegirMesa(fecha, personas, reserva);
            }
            else if (Consola.Confirmar("¿Desea cambiar de mesa? (s/n): "))
            {
                mesa = ElegirMesa(fecha, personas, reserva);
            }
            if (mesa == null) return;

            restaurante.ModificarReserva(reserva.Id, mesa.Numero, fecha, personas);
            Consola.Exito("Reserva modificada.");
        }

        private void CancelarReserva()
        {
            Reserva reserva = PedirReservaActiva("Número de reserva a cancelar: ");
            if (reserva == null) return;
            if (!Consola.Confirmar($"¿Cancelar la reserva #{reserva.Id}? (s/n): ")) return;

            restaurante.CancelarReserva(reserva.Id);
            Consola.Exito("Reserva cancelada. La mesa queda libre.");
        }

        private void EliminarReserva()
        {
            Reserva reserva = restaurante.BuscarReserva(Consola.LeerEntero("Número de reserva a eliminar: ", 1, int.MaxValue));
            if (reserva == null)
            {
                Consola.Error("No existe esa reserva.");
                return;
            }
            if (!Consola.Confirmar($"¿Eliminar definitivamente la reserva #{reserva.Id}? (s/n): ")) return;

            restaurante.EliminarReserva(reserva.Id);
            Consola.Exito("Reserva eliminada.");
        }

        private static void MostrarReservas(List<Reserva> reservas)
        {
            if (reservas.Count == 0)
            {
                Console.WriteLine("No hay reservas para mostrar.");
                return;
            }
            Console.WriteLine($"{"#",-5}{"Fecha",-18}{"Mesa",-6}{"Pers.",-7}{"Estado",-11}{"Cliente"}");
            foreach (Reserva reserva in reservas)
                Console.WriteLine(reserva);
        }

        private void ConsultarDisponibilidad()
        {
            Consola.Titulo("DISPONIBILIDAD");
            int personas = Consola.LeerEntero($"Cantidad de personas (1-{Mesa.CapacidadMaxima}): ", 1, Mesa.CapacidadMaxima);
            DateTime fecha = Consola.LeerFecha($"Fecha y hora ({Reserva.FormatoFecha}): ");
            List<Mesa> libres = restaurante.MesasDisponibles(fecha, personas, null);

            if (libres.Count == 0)
                Consola.Error("No hay mesas disponibles para esa fecha y cantidad de personas.");
            else
                MostrarMesas(libres);
        }

        private Mesa ElegirMesa(DateTime fecha, int personas, Reserva ignorar)
        {
            List<Mesa> libres = restaurante.MesasDisponibles(fecha, personas, ignorar);
            if (libres.Count == 0)
            {
                Consola.Error("No hay mesas disponibles para esa fecha y cantidad de personas.");
                return null;
            }
            Console.WriteLine("Mesas disponibles:");
            MostrarMesas(libres);
            while (true)
            {
                int numero = Consola.LeerEntero("Elija el número de mesa: ", 1, 999);
                Mesa mesa = libres.FirstOrDefault(m => m.Numero == numero);
                if (mesa != null) return mesa;
                Consola.Error("Esa mesa no está en la lista de disponibles.");
            }
        }

        private Reserva PedirReservaActiva(string mensaje)
        {
            Reserva reserva = restaurante.BuscarReserva(Consola.LeerEntero(mensaje, 1, int.MaxValue));
            if (reserva == null)
            {
                Consola.Error("No existe esa reserva.");
                return null;
            }
            if (!reserva.EstaActiva)
            {
                Consola.Error("La reserva ya está cancelada.");
                return null;
            }
            return reserva;
        }

        private static bool Contiene(string texto, string buscado)
        {
            return texto.IndexOf(buscado, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
