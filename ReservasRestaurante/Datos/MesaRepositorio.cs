using System.Collections.Generic;
using MySqlConnector;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Datos
{
    public class MesaRepositorio
    {
        private readonly ConexionBD bd;

        public MesaRepositorio(ConexionBD bd)
        {
            this.bd = bd;
        }

        public List<Mesa> ObtenerTodas()
        {
            List<Mesa> mesas = new List<Mesa>();
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "SELECT numero, capacidad, ubicacion FROM mesas ORDER BY numero", conexion);
            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                mesas.Add(Leer(lector));
            return mesas;
        }

        public Mesa ObtenerPorNumero(int numero)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "SELECT numero, capacidad, ubicacion FROM mesas WHERE numero = @numero", conexion);
            comando.Parameters.AddWithValue("@numero", numero);
            using MySqlDataReader lector = comando.ExecuteReader();
            return lector.Read() ? Leer(lector) : null;
        }

        public int Contar()
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand("SELECT COUNT(*) FROM mesas", conexion);
            return System.Convert.ToInt32(comando.ExecuteScalar());
        }

        public void Insertar(Mesa mesa)
        {
            Ejecutar("INSERT INTO mesas (numero, capacidad, ubicacion) VALUES (@numero, @capacidad, @ubicacion)", mesa);
        }

        public void Actualizar(Mesa mesa)
        {
            Ejecutar("UPDATE mesas SET capacidad = @capacidad, ubicacion = @ubicacion WHERE numero = @numero", mesa);
        }

        public void Eliminar(int numero)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand("DELETE FROM mesas WHERE numero = @numero", conexion);
            comando.Parameters.AddWithValue("@numero", numero);
            comando.ExecuteNonQuery();
        }

        private void Ejecutar(string sql, Mesa mesa)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@numero", mesa.Numero);
            comando.Parameters.AddWithValue("@capacidad", mesa.Capacidad);
            comando.Parameters.AddWithValue("@ubicacion", mesa.Ubicacion);
            comando.ExecuteNonQuery();
        }

        private static Mesa Leer(MySqlDataReader lector)
        {
            return new Mesa(lector.GetInt32("numero"), lector.GetInt32("capacidad"), lector.GetString("ubicacion"));
        }
    }
}
