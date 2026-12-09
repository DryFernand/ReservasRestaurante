using System;

namespace ReservasRestaurante.Entidades
{
    public class Mesa : Entidad
    {
        public const int CapacidadMaxima = 20;

        private int capacidad;
        private string ubicacion;

        public int Numero { get; }

        public int Capacidad
        {
            get { return capacidad; }
            set
            {
                if (value < 1 || value > CapacidadMaxima)
                    throw new ArgumentException($"La capacidad debe estar entre 1 y {CapacidadMaxima}.");
                capacidad = value;
            }
        }

        public string Ubicacion
        {
            get { return ubicacion; }
            set { ubicacion = Requerido(value, "La ubicación"); }
        }

        public Mesa(int numero, int capacidad, string ubicacion)
        {
            if (numero < 1)
                throw new ArgumentException("El número de mesa debe ser mayor que 0.");
            Numero = numero;
            Capacidad = capacidad;
            Ubicacion = ubicacion;
        }

        public override string Clave
        {
            get { return Numero.ToString(); }
        }

        public override string Descripcion()
        {
            return $"Mesa {Numero} · {Capacidad} personas · {Ubicacion}";
        }
    }
}
