using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ReservasRestaurante
{
    // Tarea 2: estructura base. Datos en memoria usando diccionarios y listas
    // individuales (sin clases de modelo todavia; esas llegan en la Tarea 4).
    internal class Program
    {
        // ===== MESAS (clave = numero de mesa) =====
        static Dictionary<int, int> mesaCapacidad = new Dictionary<int, int>();
        static Dictionary<int, string> mesaUbicacion = new Dictionary<int, string>();

        // ===== CLIENTES (clave = cedula) =====
        static Dictionary<string, string> clienteNombre = new Dictionary<string, string>();
        static Dictionary<string, string> clienteTelefono = new Dictionary<string, string>();

        // ===== RESERVAS (listas paralelas: el mismo indice es la misma reserva) =====
        static List<int> reservaId = new List<int>();
        static List<string> reservaCedula = new List<string>();
        static List<int> reservaMesa = new List<int>();
        static List<DateTime> reservaFecha = new List<DateTime>();
        static List<int> reservaPersonas = new List<int>();
        static List<string> reservaEstado = new List<string>(); // "Activa" o "Cancelada"
        static int siguienteIdReserva = 1;

        const string FormatoFecha = "dd/MM/yyyy HH:mm";
        const int DuracionReservaHoras = 2; // una mesa queda ocupada 2 horas por reserva
        const string Activa = "Activa";
        const string Cancelada = "Cancelada";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CargarDatosEjemplo();

            bool salir = false;
            while (!salir)
            {
                try
                {
                    Titulo("CONTROL DE RESERVAS - RESTAURANTE");
                    Console.WriteLine("1. Mesas");
                    Console.WriteLine("2. Clientes");
                    Console.WriteLine("3. Reservas");
                    Console.WriteLine("4. Consultar disponibilidad");
                    Console.WriteLine("0. Salir");

                    switch (LeerEntero("Opción: ", 0, 4))
                    {
                        case 1: MenuMesas(); break;
                        case 2: MenuClientes(); break;
                        case 3: MenuReservas(); break;
                        case 4: ConsultarDisponibilidad(); break;
                        case 0: salir = Confirmar("¿Seguro que desea salir? (s/n): "); break;
                    }
                }
                catch (Exception ex)
                {
                    Error("Error inesperado: " + ex.Message);
                }
            }
            Console.WriteLine("Programa finalizado. ¡Hasta luego!");
        }

        // =====================================================================
        // MESAS
        // =====================================================================
        static void MenuMesas()
        {
            bool volver = false;
            while (!volver)
            {
                try
                {
                    Titulo("MESAS");
                    Console.WriteLine("1. Agregar\n2. Buscar\n3. Modificar\n4. Eliminar\n5. Listar\n0. Volver");
                    switch (LeerEntero("Opción: ", 0, 5))
                    {
                        case 1: AgregarMesa(); break;
                        case 2: BuscarMesa(); break;
                        case 3: ModificarMesa(); break;
                        case 4: EliminarMesa(); break;
                        case 5: ListarMesas(mesaCapacidad.Keys); break;
                        case 0: volver = true; break;
                    }
                }
                catch (Exception ex)
                {
                    Error("Error inesperado: " + ex.Message);
                }
            }
        }

        static void AgregarMesa()
        {
            int numero = LeerEntero("Número de mesa: ", 1, 999);
            if (mesaCapacidad.ContainsKey(numero))
            {
                Error("Ya existe una mesa con ese número.");
                return;
            }
            int capacidad = LeerEntero("Capacidad (1-20): ", 1, 20);
            string ubicacion = LeerTexto("Ubicación (ej. Terraza, Salón): ");

            mesaCapacidad.Add(numero, capacidad);
            mesaUbicacion.Add(numero, ubicacion);
            Exito("Mesa agregada.");
        }

        static void BuscarMesa()
        {
            Console.WriteLine("Buscar por: 1. Número  2. Capacidad mínima  3. Ubicación");
            List<int> encontradas = new List<int>();
            switch (LeerEntero("Criterio: ", 1, 3))
            {
                case 1:
                    int numero = LeerEntero("Número: ", 1, 999);
                    if (mesaCapacidad.ContainsKey(numero)) encontradas.Add(numero);
                    break;
                case 2:
                    int minimo = LeerEntero("Capacidad mínima: ", 1, 20);
                    encontradas = mesaCapacidad.Keys.Where(n => mesaCapacidad[n] >= minimo).ToList();
                    break;
                case 3:
                    string texto = LeerTexto("Ubicación contiene: ");
                    encontradas = mesaUbicacion.Keys.Where(n => Contiene(mesaUbicacion[n], texto)).ToList();
                    break;
            }
            ListarMesas(encontradas);
        }

        static void ModificarMesa()
        {
            int numero = LeerEntero("Número de mesa a modificar: ", 1, 999);
            if (!mesaCapacidad.ContainsKey(numero))
            {
                Error("No existe esa mesa.");
                return;
            }
            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            int capacidad = LeerEnteroOpcional($"Capacidad [{mesaCapacidad[numero]}]: ", 1, 20, mesaCapacidad[numero]);

            // No permitir bajar la capacidad por debajo de una reserva activa
            for (int i = 0; i < reservaId.Count; i++)
            {
                if (reservaMesa[i] == numero && reservaEstado[i] == Activa && reservaPersonas[i] > capacidad)
                {
                    Error($"La reserva #{reservaId[i]} tiene {reservaPersonas[i]} personas. Capacidad no válida.");
                    return;
                }
            }
            string ubicacion = LeerTextoOpcional($"Ubicación [{mesaUbicacion[numero]}]: ", mesaUbicacion[numero]);

            mesaCapacidad[numero] = capacidad;
            mesaUbicacion[numero] = ubicacion;
            Exito("Mesa modificada.");
        }

        static void EliminarMesa()
        {
            int numero = LeerEntero("Número de mesa a eliminar: ", 1, 999);
            if (!mesaCapacidad.ContainsKey(numero))
            {
                Error("No existe esa mesa.");
                return;
            }
            if (TieneReservasActivas(m => m == numero, reservaMesa))
            {
                Error("La mesa tiene reservas activas. Cancélelas primero.");
                return;
            }
            if (!Confirmar($"¿Eliminar la mesa {numero}? (s/n): ")) return;

            mesaCapacidad.Remove(numero);
            mesaUbicacion.Remove(numero);
            Exito("Mesa eliminada.");
        }

        static void ListarMesas(IEnumerable<int> numeros)
        {
            List<int> lista = numeros.OrderBy(n => n).ToList();
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay mesas para mostrar.");
                return;
            }
            Console.WriteLine($"{"Mesa",-6}{"Capacidad",-11}{"Ubicación"}");
            foreach (int n in lista)
                Console.WriteLine($"{n,-6}{mesaCapacidad[n],-11}{mesaUbicacion[n]}");
        }

        // =====================================================================
        // CLIENTES
        // =====================================================================
        static void MenuClientes()
        {
            bool volver = false;
            while (!volver)
            {
                try
                {
                    Titulo("CLIENTES");
                    Console.WriteLine("1. Agregar\n2. Buscar\n3. Modificar\n4. Eliminar\n5. Listar\n0. Volver");
                    switch (LeerEntero("Opción: ", 0, 5))
                    {
                        case 1: AgregarCliente(); break;
                        case 2: BuscarCliente(); break;
                        case 3: ModificarCliente(); break;
                        case 4: EliminarCliente(); break;
                        case 5: ListarClientes(clienteNombre.Keys); break;
                        case 0: volver = true; break;
                    }
                }
                catch (Exception ex)
                {
                    Error("Error inesperado: " + ex.Message);
                }
            }
        }

        static void AgregarCliente()
        {
            string cedula = LeerDigitos("Cédula (11 dígitos): ", 11, false);
            if (clienteNombre.ContainsKey(cedula))
            {
                Error("Ya existe un cliente con esa cédula.");
                return;
            }
            string nombre = LeerTexto("Nombre completo: ");
            string telefono = LeerDigitos("Teléfono (10 dígitos): ", 10, false);

            clienteNombre.Add(cedula, nombre);
            clienteTelefono.Add(cedula, telefono);
            Exito("Cliente agregado.");
        }

        static void BuscarCliente()
        {
            Console.WriteLine("Buscar por: 1. Cédula  2. Nombre  3. Teléfono");
            List<string> encontrados = new List<string>();
            switch (LeerEntero("Criterio: ", 1, 3))
            {
                case 1:
                    string cedula = LeerDigitos("Cédula: ", 11, false);
                    if (clienteNombre.ContainsKey(cedula)) encontrados.Add(cedula);
                    break;
                case 2:
                    string nombre = LeerTexto("Nombre contiene: ");
                    encontrados = clienteNombre.Keys.Where(c => Contiene(clienteNombre[c], nombre)).ToList();
                    break;
                case 3:
                    string tel = LeerTexto("Teléfono contiene: ");
                    encontrados = clienteTelefono.Keys.Where(c => clienteTelefono[c].Contains(tel)).ToList();
                    break;
            }
            ListarClientes(encontrados);
        }

        static void ModificarCliente()
        {
            string cedula = LeerDigitos("Cédula del cliente a modificar: ", 11, false);
            if (!clienteNombre.ContainsKey(cedula))
            {
                Error("No existe ese cliente.");
                return;
            }
            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            string nombre = LeerTextoOpcional($"Nombre [{clienteNombre[cedula]}]: ", clienteNombre[cedula]);
            string telefono = LeerDigitos($"Teléfono [{clienteTelefono[cedula]}]: ", 10, true);
            if (telefono == "") telefono = clienteTelefono[cedula];

            clienteNombre[cedula] = nombre;
            clienteTelefono[cedula] = telefono;
            Exito("Cliente modificado.");
        }

        static void EliminarCliente()
        {
            string cedula = LeerDigitos("Cédula del cliente a eliminar: ", 11, false);
            if (!clienteNombre.ContainsKey(cedula))
            {
                Error("No existe ese cliente.");
                return;
            }
            if (TieneReservasActivas(c => c == cedula, reservaCedula))
            {
                Error("El cliente tiene reservas activas. Cancélelas primero.");
                return;
            }
            if (!Confirmar($"¿Eliminar a {clienteNombre[cedula]}? (s/n): ")) return;

            clienteNombre.Remove(cedula);
            clienteTelefono.Remove(cedula);
            Exito("Cliente eliminado.");
        }

        static void ListarClientes(IEnumerable<string> cedulas)
        {
            List<string> lista = cedulas.OrderBy(c => clienteNombre[c]).ToList();
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay clientes para mostrar.");
                return;
            }
            Console.WriteLine($"{"Cédula",-13}{"Teléfono",-12}{"Nombre"}");
            foreach (string c in lista)
                Console.WriteLine($"{c,-13}{clienteTelefono[c],-12}{clienteNombre[c]}");
        }

        // =====================================================================
        // RESERVAS
        // =====================================================================
        static void MenuReservas()
        {
            bool volver = false;
            while (!volver)
            {
                try
                {
                    Titulo("RESERVAS");
                    Console.WriteLine("1. Agregar\n2. Buscar\n3. Modificar\n4. Cancelar\n5. Eliminar\n6. Listar\n0. Volver");
                    switch (LeerEntero("Opción: ", 0, 6))
                    {
                        case 1: AgregarReserva(); break;
                        case 2: BuscarReserva(); break;
                        case 3: ModificarReserva(); break;
                        case 4: CancelarReserva(); break;
                        case 5: EliminarReserva(); break;
                        case 6: ListarReservas(Enumerable.Range(0, reservaId.Count)); break;
                        case 0: volver = true; break;
                    }
                }
                catch (Exception ex)
                {
                    Error("Error inesperado: " + ex.Message);
                }
            }
        }

        static void AgregarReserva()
        {
            if (clienteNombre.Count == 0 || mesaCapacidad.Count == 0)
            {
                Error("Debe existir al menos un cliente y una mesa.");
                return;
            }
            string cedula = LeerDigitos("Cédula del cliente: ", 11, false);
            if (!clienteNombre.ContainsKey(cedula))
            {
                Error("No existe ese cliente. Regístrelo primero.");
                return;
            }
            int personas = LeerEntero("Cantidad de personas (1-20): ", 1, 20);
            DateTime fecha = LeerFecha($"Fecha y hora ({FormatoFecha}): ");

            int mesa = ElegirMesaDisponible(fecha, personas, -1);
            if (mesa == -1) return;

            reservaId.Add(siguienteIdReserva);
            reservaCedula.Add(cedula);
            reservaMesa.Add(mesa);
            reservaFecha.Add(fecha);
            reservaPersonas.Add(personas);
            reservaEstado.Add(Activa);
            Exito($"Reserva #{siguienteIdReserva} creada para {clienteNombre[cedula]} en la mesa {mesa}.");
            siguienteIdReserva++;
        }

        static void BuscarReserva()
        {
            Console.WriteLine("Buscar por: 1. Número  2. Cédula del cliente  3. Fecha  4. Mesa  5. Estado");
            List<int> indices = new List<int>();
            switch (LeerEntero("Criterio: ", 1, 5))
            {
                case 1:
                    int i = reservaId.IndexOf(LeerEntero("Número de reserva: ", 1, int.MaxValue));
                    if (i >= 0) indices.Add(i);
                    break;
                case 2:
                    string cedula = LeerDigitos("Cédula: ", 11, false);
                    indices = IndicesDonde(x => reservaCedula[x] == cedula);
                    break;
                case 3:
                    DateTime dia = LeerSoloFecha("Fecha (dd/MM/yyyy): ");
                    indices = IndicesDonde(x => reservaFecha[x].Date == dia);
                    break;
                case 4:
                    int mesa = LeerEntero("Número de mesa: ", 1, 999);
                    indices = IndicesDonde(x => reservaMesa[x] == mesa);
                    break;
                case 5:
                    string estado = LeerEntero("1. Activa  2. Cancelada: ", 1, 2) == 1 ? Activa : Cancelada;
                    indices = IndicesDonde(x => reservaEstado[x] == estado);
                    break;
            }
            ListarReservas(indices);
        }

        static void ModificarReserva()
        {
            int i = PedirReservaActiva("Número de reserva a modificar: ");
            if (i == -1) return;

            Console.WriteLine("(Presione Enter para mantener el valor actual)");
            int personas = LeerEnteroOpcional($"Personas [{reservaPersonas[i]}]: ", 1, 20, reservaPersonas[i]);
            DateTime fecha = LeerFechaOpcional($"Fecha y hora [{reservaFecha[i].ToString(FormatoFecha)}]: ", reservaFecha[i]);

            int mesa = reservaMesa[i];
            if (!MesaDisponible(mesa, fecha, personas, reservaId[i]))
            {
                Console.WriteLine($"La mesa {mesa} ya no sirve para esos datos. Elija otra.");
                mesa = ElegirMesaDisponible(fecha, personas, reservaId[i]);
                if (mesa == -1) return;
            }
            else if (Confirmar("¿Desea cambiar de mesa? (s/n): "))
            {
                mesa = ElegirMesaDisponible(fecha, personas, reservaId[i]);
                if (mesa == -1) return;
            }

            reservaPersonas[i] = personas;
            reservaFecha[i] = fecha;
            reservaMesa[i] = mesa;
            Exito("Reserva modificada.");
        }

        static void CancelarReserva()
        {
            int i = PedirReservaActiva("Número de reserva a cancelar: ");
            if (i == -1) return;
            if (!Confirmar($"¿Cancelar la reserva #{reservaId[i]}? (s/n): ")) return;

            reservaEstado[i] = Cancelada;
            Exito("Reserva cancelada. La mesa queda libre.");
        }

        static void EliminarReserva()
        {
            int i = reservaId.IndexOf(LeerEntero("Número de reserva a eliminar: ", 1, int.MaxValue));
            if (i == -1)
            {
                Error("No existe esa reserva.");
                return;
            }
            if (!Confirmar($"¿Eliminar definitivamente la reserva #{reservaId[i]}? (s/n): ")) return;

            reservaId.RemoveAt(i);
            reservaCedula.RemoveAt(i);
            reservaMesa.RemoveAt(i);
            reservaFecha.RemoveAt(i);
            reservaPersonas.RemoveAt(i);
            reservaEstado.RemoveAt(i);
            Exito("Reserva eliminada.");
        }

        static void ListarReservas(IEnumerable<int> indices)
        {
            List<int> lista = indices.OrderBy(i => reservaFecha[i]).ToList();
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay reservas para mostrar.");
                return;
            }
            Console.WriteLine($"{"#",-5}{"Fecha",-18}{"Mesa",-6}{"Pers.",-7}{"Estado",-11}{"Cliente"}");
            foreach (int i in lista)
            {
                string nombre = clienteNombre.TryGetValue(reservaCedula[i], out string n) ? n : "(cliente eliminado)";
                Console.WriteLine($"{reservaId[i],-5}{reservaFecha[i].ToString(FormatoFecha),-18}{reservaMesa[i],-6}" +
                                  $"{reservaPersonas[i],-7}{reservaEstado[i],-11}{nombre} ({reservaCedula[i]})");
            }
        }

        // =====================================================================
        // DISPONIBILIDAD
        // =====================================================================
        static void ConsultarDisponibilidad()
        {
            Titulo("DISPONIBILIDAD");
            int personas = LeerEntero("Cantidad de personas (1-20): ", 1, 20);
            DateTime fecha = LeerFecha($"Fecha y hora ({FormatoFecha}): ");
            List<int> libres = MesasDisponibles(fecha, personas, -1);

            if (libres.Count == 0)
                Error("No hay mesas disponibles para esa fecha y cantidad de personas.");
            else
                ListarMesas(libres);
        }

        // Una mesa esta disponible si tiene capacidad suficiente y no tiene otra
        // reserva activa que se cruce dentro de la duracion de una reserva.
        static bool MesaDisponible(int mesa, DateTime fecha, int personas, int ignorarId)
        {
            if (!mesaCapacidad.ContainsKey(mesa) || mesaCapacidad[mesa] < personas) return false;
            for (int i = 0; i < reservaId.Count; i++)
            {
                if (reservaId[i] == ignorarId || reservaMesa[i] != mesa || reservaEstado[i] != Activa) continue;
                if (Math.Abs((reservaFecha[i] - fecha).TotalHours) < DuracionReservaHoras) return false;
            }
            return true;
        }

        static List<int> MesasDisponibles(DateTime fecha, int personas, int ignorarId)
        {
            return mesaCapacidad.Keys.Where(m => MesaDisponible(m, fecha, personas, ignorarId))
                                     .OrderBy(m => m).ToList();
        }

        // Muestra las mesas libres y pide una. Devuelve -1 si no hay ninguna.
        static int ElegirMesaDisponible(DateTime fecha, int personas, int ignorarId)
        {
            List<int> libres = MesasDisponibles(fecha, personas, ignorarId);
            if (libres.Count == 0)
            {
                Error("No hay mesas disponibles para esa fecha y cantidad de personas.");
                return -1;
            }
            Console.WriteLine("Mesas disponibles:");
            ListarMesas(libres);
            while (true)
            {
                int mesa = LeerEntero("Elija el número de mesa: ", 1, 999);
                if (libres.Contains(mesa)) return mesa;
                Error("Esa mesa no está en la lista de disponibles.");
            }
        }

        static int PedirReservaActiva(string mensaje)
        {
            int i = reservaId.IndexOf(LeerEntero(mensaje, 1, int.MaxValue));
            if (i == -1)
            {
                Error("No existe esa reserva.");
                return -1;
            }
            if (reservaEstado[i] != Activa)
            {
                Error("La reserva ya está cancelada.");
                return -1;
            }
            return i;
        }

        static bool TieneReservasActivas<T>(Func<T, bool> coincide, List<T> columna)
        {
            for (int i = 0; i < reservaId.Count; i++)
                if (reservaEstado[i] == Activa && coincide(columna[i])) return true;
            return false;
        }

        static List<int> IndicesDonde(Func<int, bool> condicion)
        {
            return Enumerable.Range(0, reservaId.Count).Where(condicion).ToList();
        }

        // =====================================================================
        // LECTURA Y VALIDACION DE DATOS
        // =====================================================================
        static string LeerLinea(string mensaje)
        {
            Console.Write(mensaje);
            string linea = Console.ReadLine();
            if (linea == null) // la entrada estandar se cerro (no hay mas teclado)
            {
                Console.WriteLine("\nEntrada finalizada.");
                Environment.Exit(0);
            }
            return linea.Trim();
        }

        static string LeerTexto(string mensaje)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto != "") return texto;
                Error("Este campo no puede estar vacío.");
            }
        }

        static string LeerTextoOpcional(string mensaje, string actual)
        {
            string texto = LeerLinea(mensaje);
            return texto == "" ? actual : texto;
        }

        static int LeerEntero(string mensaje, int min, int max)
        {
            while (true)
            {
                if (int.TryParse(LeerLinea(mensaje), out int valor) && valor >= min && valor <= max)
                    return valor;
                Error(max == int.MaxValue
                    ? $"Ingrese un número entero mayor o igual a {min}."
                    : $"Ingrese un número entero entre {min} y {max}.");
            }
        }

        static int LeerEnteroOpcional(string mensaje, int min, int max, int actual)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto == "") return actual;
                if (int.TryParse(texto, out int valor) && valor >= min && valor <= max) return valor;
                Error($"Ingrese un número entero entre {min} y {max}.");
            }
        }

        // Lee solo digitos (acepta guiones y los quita). Si permitirVacio, devuelve "".
        static string LeerDigitos(string mensaje, int largo, bool permitirVacio)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje).Replace("-", "");
                if (texto == "" && permitirVacio) return "";
                if (texto.Length == largo && texto.All(char.IsDigit)) return texto;
                Error($"Debe tener exactamente {largo} dígitos.");
            }
        }

        static DateTime LeerFecha(string mensaje)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (ValidarFechaFutura(texto, out DateTime fecha)) return fecha;
            }
        }

        static DateTime LeerFechaOpcional(string mensaje, DateTime actual)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto == "") return actual;
                if (ValidarFechaFutura(texto, out DateTime fecha)) return fecha;
            }
        }

        static bool ValidarFechaFutura(string texto, out DateTime fecha)
        {
            if (!DateTime.TryParseExact(texto, FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                Error($"Formato inválido. Use {FormatoFecha} (ej. 25/12/2026 20:30).");
                return false;
            }
            if (fecha <= DateTime.Now)
            {
                Error("La fecha debe ser futura.");
                return false;
            }
            return true;
        }

        static DateTime LeerSoloFecha(string mensaje)
        {
            while (true)
            {
                if (DateTime.TryParseExact(LeerLinea(mensaje), "dd/MM/yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime dia))
                    return dia;
                Error("Formato inválido. Use dd/MM/yyyy.");
            }
        }

        static bool Confirmar(string mensaje)
        {
            while (true)
            {
                string r = LeerLinea(mensaje).ToLower();
                if (r == "s") return true;
                if (r == "n") return false;
                Error("Responda 's' o 'n'.");
            }
        }

        static bool Contiene(string texto, string buscado)
        {
            return texto.IndexOf(buscado, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // =====================================================================
        // UTILIDADES DE PANTALLA
        // =====================================================================
        static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"===== {texto} =====");
            Console.ResetColor();
        }

        static void Error(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ " + mensaje);
            Console.ResetColor();
        }

        static void Exito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ " + mensaje);
            Console.ResetColor();
        }

        // Datos de ejemplo para poder probar sin escribir todo desde cero
        static void CargarDatosEjemplo()
        {
            int[] numeros = { 1, 2, 3, 4, 5 };
            int[] capacidades = { 2, 4, 4, 6, 8 };
            string[] ubicaciones = { "Terraza", "Salón", "Salón", "Salón", "Privado" };
            for (int i = 0; i < numeros.Length; i++)
            {
                mesaCapacidad.Add(numeros[i], capacidades[i]);
                mesaUbicacion.Add(numeros[i], ubicaciones[i]);
            }

            clienteNombre.Add("00112345678", "Ana Pérez");
            clienteTelefono.Add("00112345678", "8095551234");
            clienteNombre.Add("40298765432", "Luis Gómez");
            clienteTelefono.Add("40298765432", "8295554321");

            reservaId.Add(siguienteIdReserva++);
            reservaCedula.Add("00112345678");
            reservaMesa.Add(2);
            reservaFecha.Add(DateTime.Today.AddDays(1).AddHours(20));
            reservaPersonas.Add(3);
            reservaEstado.Add(Activa);
        }
    }
}
