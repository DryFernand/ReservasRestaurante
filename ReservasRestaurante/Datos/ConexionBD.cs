using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace ReservasRestaurante.Datos
{
    public class ConexionBD
    {
        private const string ArchivoConfiguracion = "appsettings.json";
        private const string ArchivoScript = "BaseDatos.sql";

        private readonly string cadenaConexion;

        public ConexionBD(string cadenaConexion)
        {
            this.cadenaConexion = cadenaConexion;
        }

        public static ConexionBD DesdeConfiguracion()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, ArchivoConfiguracion);
            if (!File.Exists(ruta))
                throw new InvalidOperationException(
                    $"No se encontró {ArchivoConfiguracion}. Copie appsettings.example.json como appsettings.json y escriba su contraseña de MySQL.");

            using JsonDocument json = JsonDocument.Parse(File.ReadAllText(ruta));
            string cadena = json.RootElement.GetProperty("ConnectionStrings").GetProperty("MySql").GetString();
            return new ConexionBD(cadena);
        }

        public MySqlConnection Abrir()
        {
            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public void Inicializar()
        {
            MySqlConnectionStringBuilder datos = new MySqlConnectionStringBuilder(cadenaConexion);
            string baseDatos = datos.Database;
            datos.Database = "";

            using (MySqlConnection servidor = new MySqlConnection(datos.ConnectionString))
            {
                servidor.Open();
                using MySqlCommand crear = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS `{baseDatos}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", servidor);
                crear.ExecuteNonQuery();
            }

            string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Datos", ArchivoScript));
            using MySqlConnection conexion = Abrir();
            using MySqlCommand comando = new MySqlCommand(script, conexion);
            comando.ExecuteNonQuery();
        }
    }
}
