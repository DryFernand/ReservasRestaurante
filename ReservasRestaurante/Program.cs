using System;
using MySqlConnector;
using ReservasRestaurante.Datos;
using ReservasRestaurante.Interfaz;
using ReservasRestaurante.Servicios;

namespace ReservasRestaurante
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ConexionBD bd;
            try
            {
                bd = ConexionBD.DesdeConfiguracion();
                bd.Inicializar();
            }
            catch (Exception ex) when (ex is MySqlException || ex is InvalidOperationException)
            {
                Consola.Error("No se pudo conectar a la base de datos: " + ex.Message);
                return;
            }

            Menu menu = new Menu(new Restaurante(bd));
            menu.Iniciar();
        }
    }
}
