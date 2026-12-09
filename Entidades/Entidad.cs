using System;

namespace ReservasRestaurante.Entidades
{
    // Clase base abstracta de todas las entidades del dominio.
    public abstract class Entidad
    {
        public abstract string Clave { get; }

        public abstract string Descripcion();

        public override string ToString()
        {
            return Descripcion();
        }

        protected static string Requerido(string valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"{campo} no puede estar vacío.");
            return valor.Trim();
        }
    }
}
