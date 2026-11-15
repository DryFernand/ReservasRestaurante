using System;
using System.Linq;

namespace ReservasRestaurante.Modelos
{
    public class Cliente
    {
        public const int LargoCedula = 11;
        public const int LargoTelefono = 10;

        private string nombre;
        private string telefono;

        public string Cedula { get; }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                nombre = value.Trim();
            }
        }

        public string Telefono
        {
            get { return telefono; }
            set
            {
                if (!SonDigitos(value, LargoTelefono))
                    throw new ArgumentException($"El teléfono debe tener {LargoTelefono} dígitos.");
                telefono = value;
            }
        }

        public Cliente(string cedula, string nombre, string telefono)
        {
            if (!SonDigitos(cedula, LargoCedula))
                throw new ArgumentException($"La cédula debe tener {LargoCedula} dígitos.");
            Cedula = cedula;
            Nombre = nombre;
            Telefono = telefono;
        }

        private static bool SonDigitos(string texto, int largo)
        {
            return texto != null && texto.Length == largo && texto.All(char.IsDigit);
        }

        public override string ToString()
        {
            return $"{Cedula,-13}{Telefono,-12}{Nombre}";
        }
    }
}
