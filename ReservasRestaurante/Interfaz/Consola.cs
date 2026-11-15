using System;
using System.Globalization;
using System.Linq;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Interfaz
{
    public static class Consola
    {
        public static string LeerLinea(string mensaje)
        {
            Console.Write(mensaje);
            string linea = Console.ReadLine();
            if (linea == null)
            {
                Console.WriteLine("\nEntrada finalizada.");
                Environment.Exit(0);
            }
            return linea.Trim();
        }

        public static string LeerTexto(string mensaje)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto != "") return texto;
                Error("Este campo no puede estar vacío.");
            }
        }

        public static string LeerTextoOpcional(string mensaje, string actual)
        {
            string texto = LeerLinea(mensaje);
            return texto == "" ? actual : texto;
        }

        public static int LeerEntero(string mensaje, int min, int max)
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

        public static int LeerEnteroOpcional(string mensaje, int min, int max, int actual)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto == "") return actual;
                if (int.TryParse(texto, out int valor) && valor >= min && valor <= max) return valor;
                Error($"Ingrese un número entero entre {min} y {max}.");
            }
        }

        public static string LeerDigitos(string mensaje, int largo, string actual = null)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje).Replace("-", "");
                if (texto == "" && actual != null) return actual;
                if (texto.Length == largo && texto.All(char.IsDigit)) return texto;
                Error($"Debe tener exactamente {largo} dígitos.");
            }
        }

        public static DateTime LeerFecha(string mensaje)
        {
            while (true)
            {
                if (EsFechaFutura(LeerLinea(mensaje), out DateTime fecha)) return fecha;
            }
        }

        public static DateTime LeerFechaOpcional(string mensaje, DateTime actual)
        {
            while (true)
            {
                string texto = LeerLinea(mensaje);
                if (texto == "") return actual;
                if (EsFechaFutura(texto, out DateTime fecha)) return fecha;
            }
        }

        public static DateTime LeerDia(string mensaje)
        {
            while (true)
            {
                if (DateTime.TryParseExact(LeerLinea(mensaje), "dd/MM/yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime dia))
                    return dia;
                Error("Formato inválido. Use dd/MM/yyyy.");
            }
        }

        private static bool EsFechaFutura(string texto, out DateTime fecha)
        {
            if (!DateTime.TryParseExact(texto, Reserva.FormatoFecha, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out fecha))
            {
                Error($"Formato inválido. Use {Reserva.FormatoFecha} (ej. 25/12/2026 20:30).");
                return false;
            }
            if (fecha <= DateTime.Now)
            {
                Error("La fecha debe ser futura.");
                return false;
            }
            return true;
        }

        public static bool Confirmar(string mensaje)
        {
            while (true)
            {
                string respuesta = LeerLinea(mensaje).ToLower();
                if (respuesta == "s") return true;
                if (respuesta == "n") return false;
                Error("Responda 's' o 'n'.");
            }
        }

        public static void Titulo(string texto)
        {
            Console.WriteLine();
            Escribir($"===== {texto} =====", ConsoleColor.Cyan);
        }

        public static void Error(string mensaje)
        {
            Escribir("✗ " + mensaje, ConsoleColor.Red);
        }

        public static void Exito(string mensaje)
        {
            Escribir("✓ " + mensaje, ConsoleColor.Green);
        }

        private static void Escribir(string texto, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(texto);
            Console.ResetColor();
        }
    }
}
