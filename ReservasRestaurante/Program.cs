using System;
using ReservasRestaurante.Interfaz;
using ReservasRestaurante.Servicios;

namespace ReservasRestaurante
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Restaurante restaurante = new Restaurante();
            restaurante.CargarDatosEjemplo();

            Menu menu = new Menu(restaurante);
            menu.Iniciar();
        }
    }
}
