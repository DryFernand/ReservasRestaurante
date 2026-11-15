using System;

namespace ReservasRestaurante.Modelos
{
    public class Mesa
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
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La ubicación no puede estar vacía.");
                ubicacion = value.Trim();
            }
        }

        public Mesa(int numero, int capacidad, string ubicacion)
        {
            if (numero < 1)
                throw new ArgumentException("El número de mesa debe ser mayor que 0.");
            Numero = numero;
            Capacidad = capacidad;
            Ubicacion = ubicacion;
        }

        public override string ToString()
        {
            return $"{Numero,-6}{Capacidad,-11}{Ubicacion}";
        }
    }
}
