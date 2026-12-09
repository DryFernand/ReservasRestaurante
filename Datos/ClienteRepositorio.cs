using MySqlConnector;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Datos
{
    public class ClienteRepositorio : Repositorio<Cliente>
    {
        public ClienteRepositorio(ConexionBD bd) : base(bd)
        {
        }

        protected override string Tabla => "clientes";
        protected override string ColumnaClave => "cedula";
        protected override string Consulta => "SELECT cedula, nombre, telefono FROM clientes";
        protected override string Orden => "nombre";

        public override void Insertar(Cliente cliente)
        {
            Ejecutar("INSERT INTO clientes (cedula, nombre, telefono) VALUES (@cedula, @nombre, @telefono)",
                     Parametros(cliente));
        }

        public override void Actualizar(Cliente cliente)
        {
            Ejecutar("UPDATE clientes SET nombre = @nombre, telefono = @telefono WHERE cedula = @cedula",
                     Parametros(cliente));
        }

        private static MySqlParameter[] Parametros(Cliente cliente)
        {
            return new[]
            {
                Parametro("@cedula", cliente.Cedula),
                Parametro("@nombre", cliente.Nombre),
                Parametro("@telefono", cliente.Telefono)
            };
        }

        protected override Cliente Leer(MySqlDataReader lector)
        {
            return new Cliente(lector.GetString("cedula"), lector.GetString("nombre"), lector.GetString("telefono"));
        }
    }
}
