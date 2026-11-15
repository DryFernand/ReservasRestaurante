using System;
using System.Collections.Generic;
using MySqlConnector;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Datos
{
    public class ClienteRepositorio
    {
        private readonly ConexionBD bd;

        public ClienteRepositorio(ConexionBD bd)
        {
            this.bd = bd;
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> clientes = new List<Cliente>();
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "SELECT cedula, nombre, telefono FROM clientes ORDER BY nombre", conexion);
            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                clientes.Add(Leer(lector));
            return clientes;
        }

        public Cliente ObtenerPorCedula(string cedula)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "SELECT cedula, nombre, telefono FROM clientes WHERE cedula = @cedula", conexion);
            comando.Parameters.AddWithValue("@cedula", cedula);
            using MySqlDataReader lector = comando.ExecuteReader();
            return lector.Read() ? Leer(lector) : null;
        }

        public int Contar()
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand("SELECT COUNT(*) FROM clientes", conexion);
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        public void Insertar(Cliente cliente)
        {
            Ejecutar("INSERT INTO clientes (cedula, nombre, telefono) VALUES (@cedula, @nombre, @telefono)", cliente);
        }

        public void Actualizar(Cliente cliente)
        {
            Ejecutar("UPDATE clientes SET nombre = @nombre, telefono = @telefono WHERE cedula = @cedula", cliente);
        }

        public void Eliminar(string cedula)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand("DELETE FROM clientes WHERE cedula = @cedula", conexion);
            comando.Parameters.AddWithValue("@cedula", cedula);
            comando.ExecuteNonQuery();
        }

        private void Ejecutar(string sql, Cliente cliente)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@cedula", cliente.Cedula);
            comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
            comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
            comando.ExecuteNonQuery();
        }

        private static Cliente Leer(MySqlDataReader lector)
        {
            return new Cliente(lector.GetString("cedula"), lector.GetString("nombre"), lector.GetString("telefono"));
        }
    }
}
