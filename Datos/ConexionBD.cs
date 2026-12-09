using System;
using System.IO;
using MySqlConnector;

namespace ReservasRestaurante.Datos
{
    public class ConexionBD
    {
        private const string RecursoScript = "BaseDatos.sql";

        private readonly string cadenaConexion;

        public ConexionBD(string cadenaConexion)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
                throw new InvalidOperationException(
                    "Falta la cadena de conexión 'MySql'. Copie appsettings.example.json como appsettings.json y escriba su contraseña.");
            this.cadenaConexion = cadenaConexion;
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

            using MySqlConnection conexion = Abrir();
            using MySqlCommand comando = new MySqlCommand(LeerScript(), conexion);
            comando.ExecuteNonQuery();
        }

        private static string LeerScript()
        {
            using Stream recurso = typeof(ConexionBD).Assembly.GetManifestResourceStream(RecursoScript);
            using StreamReader lector = new StreamReader(recurso);
            return lector.ReadToEnd();
        }
    }
}
