using System.Collections.Generic;
using MySqlConnector;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Datos
{
    public class MesaRepositorio : Repositorio<Mesa>
    {
        public MesaRepositorio(ConexionBD bd) : base(bd)
        {
        }

        protected override string Tabla => "mesas";
        protected override string ColumnaClave => "numero";
        protected override string Consulta => "SELECT numero, capacidad, ubicacion FROM mesas";
        protected override string Orden => "numero";

        public List<Mesa> ObtenerConCapacidad(int personas)
        {
            return Consultar("WHERE capacidad >= @personas", Parametro("@personas", personas));
        }

        public override void Insertar(Mesa mesa)
        {
            Ejecutar("INSERT INTO mesas (numero, capacidad, ubicacion) VALUES (@numero, @capacidad, @ubicacion)",
                     Parametros(mesa));
        }

        public override void Actualizar(Mesa mesa)
        {
            Ejecutar("UPDATE mesas SET capacidad = @capacidad, ubicacion = @ubicacion WHERE numero = @numero",
                     Parametros(mesa));
        }

        private static MySqlParameter[] Parametros(Mesa mesa)
        {
            return new[]
            {
                Parametro("@numero", mesa.Numero),
                Parametro("@capacidad", mesa.Capacidad),
                Parametro("@ubicacion", mesa.Ubicacion)
            };
        }

        protected override Mesa Leer(MySqlDataReader lector)
        {
            return new Mesa(lector.GetInt32("numero"), lector.GetInt32("capacidad"), lector.GetString("ubicacion"));
        }
    }
}
