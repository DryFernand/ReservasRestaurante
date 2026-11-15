using System;
using System.Collections.Generic;
using MySqlConnector;
using ReservasRestaurante.Modelos;

namespace ReservasRestaurante.Datos
{
    public class ReservaRepositorio
    {
        private const string Consulta =
            "SELECT r.id, r.fecha, r.personas, r.estado, " +
            "       c.cedula, c.nombre, c.telefono, " +
            "       m.numero, m.capacidad, m.ubicacion " +
            "FROM reservas r " +
            "JOIN clientes c ON c.cedula = r.cedula " +
            "JOIN mesas m ON m.numero = r.mesa ";

        private readonly ConexionBD bd;

        public ReservaRepositorio(ConexionBD bd)
        {
            this.bd = bd;
        }

        public List<Reserva> ObtenerTodas()
        {
            List<Reserva> reservas = new List<Reserva>();
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(Consulta + "ORDER BY r.fecha", conexion);
            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                reservas.Add(Leer(lector));
            return reservas;
        }

        public Reserva ObtenerPorId(int id)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(Consulta + "WHERE r.id = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            using MySqlDataReader lector = comando.ExecuteReader();
            return lector.Read() ? Leer(lector) : null;
        }

        public void Insertar(Reserva reserva)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "INSERT INTO reservas (cedula, mesa, fecha, personas, estado) " +
                "VALUES (@cedula, @mesa, @fecha, @personas, @estado)", conexion);
            AgregarParametros(comando, reserva);
            comando.ExecuteNonQuery();
            reserva.Id = (int)comando.LastInsertedId;
        }

        public void Actualizar(Reserva reserva)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "UPDATE reservas SET mesa = @mesa, fecha = @fecha, personas = @personas, estado = @estado " +
                "WHERE id = @id", conexion);
            AgregarParametros(comando, reserva);
            comando.Parameters.AddWithValue("@id", reserva.Id);
            comando.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand("DELETE FROM reservas WHERE id = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            comando.ExecuteNonQuery();
        }

        private static void AgregarParametros(MySqlCommand comando, Reserva reserva)
        {
            comando.Parameters.AddWithValue("@cedula", reserva.Cliente.Cedula);
            comando.Parameters.AddWithValue("@mesa", reserva.Mesa.Numero);
            comando.Parameters.AddWithValue("@fecha", reserva.Fecha);
            comando.Parameters.AddWithValue("@personas", reserva.Personas);
            comando.Parameters.AddWithValue("@estado", reserva.Estado.ToString());
        }

        private static Reserva Leer(MySqlDataReader lector)
        {
            Cliente cliente = new Cliente(lector.GetString("cedula"), lector.GetString("nombre"), lector.GetString("telefono"));
            Mesa mesa = new Mesa(lector.GetInt32("numero"), lector.GetInt32("capacidad"), lector.GetString("ubicacion"));
            EstadoReserva estado = Enum.Parse<EstadoReserva>(lector.GetString("estado"));

            return new Reserva(lector.GetInt32("id"), cliente, mesa, lector.GetDateTime("fecha"),
                               lector.GetInt32("personas"), estado);
        }
    }
}
