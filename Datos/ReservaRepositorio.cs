using System;
using System.Collections.Generic;
using MySqlConnector;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Datos
{
    public class ReservaRepositorio : Repositorio<Reserva>
    {
        public ReservaRepositorio(ConexionBD bd) : base(bd)
        {
        }

        protected override string Tabla => "reservas";
        protected override string ColumnaClave => "id";
        protected override string Orden => "r.fecha";
        protected override string Consulta =>
            "SELECT r.id, r.fecha, r.personas, r.estado, " +
            "       c.cedula, c.nombre, c.telefono, " +
            "       m.numero, m.capacidad, m.ubicacion " +
            "FROM reservas r " +
            "JOIN clientes c ON c.cedula = r.cedula " +
            "JOIN mesas m ON m.numero = r.mesa";

        public List<Reserva> ObtenerFiltradas(DateTime? dia, EstadoReserva? estado)
        {
            List<string> condiciones = new List<string>();
            List<MySqlParameter> parametros = new List<MySqlParameter>();

            if (dia.HasValue)
            {
                condiciones.Add("r.fecha >= @desde AND r.fecha < @hasta");
                parametros.Add(Parametro("@desde", dia.Value.Date));
                parametros.Add(Parametro("@hasta", dia.Value.Date.AddDays(1)));
            }
            if (estado.HasValue)
            {
                condiciones.Add("r.estado = @estado");
                parametros.Add(Parametro("@estado", estado.Value.ToString()));
            }

            string filtro = condiciones.Count == 0 ? "" : "WHERE " + string.Join(" AND ", condiciones);
            return Consultar(filtro, parametros.ToArray());
        }

        public HashSet<int> MesasOcupadas(DateTime fecha, int ignorarReserva)
        {
            HashSet<int> ocupadas = new HashSet<int>();
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = new MySqlCommand(
                "SELECT DISTINCT mesa FROM reservas " +
                "WHERE estado = 'Activa' AND id <> @id AND fecha > @desde AND fecha < @hasta", conexion);
            comando.Parameters.AddWithValue("@id", ignorarReserva);
            comando.Parameters.AddWithValue("@desde", fecha.AddHours(-Reserva.DuracionHoras));
            comando.Parameters.AddWithValue("@hasta", fecha.AddHours(Reserva.DuracionHoras));
            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                ocupadas.Add(lector.GetInt32(0));
            return ocupadas;
        }

        public bool ExisteActivaDeMesa(int numero)
        {
            return Convert.ToBoolean(Escalar(
                "SELECT EXISTS(SELECT 1 FROM reservas WHERE mesa = @mesa AND estado = 'Activa')",
                Parametro("@mesa", numero)));
        }

        public bool ExisteActivaDeCliente(string cedula)
        {
            return Convert.ToBoolean(Escalar(
                "SELECT EXISTS(SELECT 1 FROM reservas WHERE cedula = @cedula AND estado = 'Activa')",
                Parametro("@cedula", cedula)));
        }

        public int MaximoPersonasActivas(int numero)
        {
            return Convert.ToInt32(Escalar(
                "SELECT COALESCE(MAX(personas), 0) FROM reservas WHERE mesa = @mesa AND estado = 'Activa'",
                Parametro("@mesa", numero)));
        }

        public int ContarActivas(DateTime? dia)
        {
            if (!dia.HasValue)
                return Convert.ToInt32(Escalar("SELECT COUNT(*) FROM reservas WHERE estado = 'Activa'"));

            return Convert.ToInt32(Escalar(
                "SELECT COUNT(*) FROM reservas WHERE estado = 'Activa' AND fecha >= @desde AND fecha < @hasta",
                Parametro("@desde", dia.Value.Date), Parametro("@hasta", dia.Value.Date.AddDays(1))));
        }

        public override void Insertar(Reserva reserva)
        {
            reserva.Id = Convert.ToInt32(Escalar(
                "INSERT INTO reservas (cedula, mesa, fecha, personas, estado) " +
                "VALUES (@cedula, @mesa, @fecha, @personas, @estado); SELECT LAST_INSERT_ID();",
                Parametros(reserva)));
        }

        public override void Actualizar(Reserva reserva)
        {
            Ejecutar("UPDATE reservas SET mesa = @mesa, fecha = @fecha, personas = @personas, estado = @estado " +
                     "WHERE id = @id", Parametros(reserva));
        }

        private static MySqlParameter[] Parametros(Reserva reserva)
        {
            return new[]
            {
                Parametro("@id", reserva.Id),
                Parametro("@cedula", reserva.Cliente.Cedula),
                Parametro("@mesa", reserva.Mesa.Numero),
                Parametro("@fecha", reserva.Fecha),
                Parametro("@personas", reserva.Personas),
                Parametro("@estado", reserva.Estado.ToString())
            };
        }

        protected override Reserva Leer(MySqlDataReader lector)
        {
            Cliente cliente = new Cliente(lector.GetString("cedula"), lector.GetString("nombre"), lector.GetString("telefono"));
            Mesa mesa = new Mesa(lector.GetInt32("numero"), lector.GetInt32("capacidad"), lector.GetString("ubicacion"));
            EstadoReserva estado = Enum.Parse<EstadoReserva>(lector.GetString("estado"));

            return new Reserva(lector.GetInt32("id"), cliente, mesa, lector.GetDateTime("fecha"),
                               lector.GetInt32("personas"), estado);
        }
    }
}
