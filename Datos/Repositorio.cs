using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Datos
{
    // Repositorio base abstracto: concentra el acceso ADO.NET (conexión, comandos, parámetros, lectura)
    public abstract class Repositorio<T> where T : Entidad
    {
        protected readonly ConexionBD bd;

        protected Repositorio(ConexionBD bd)
        {
            this.bd = bd;
        }

        protected abstract string Tabla { get; }
        protected abstract string ColumnaClave { get; }
        protected abstract string Consulta { get; }
        protected abstract string Orden { get; }

        protected abstract T Leer(MySqlDataReader lector);
        public abstract void Insertar(T entidad);
        public abstract void Actualizar(T entidad);

        public List<T> ObtenerTodos()
        {
            return Consultar("");
        }

        public T ObtenerPorClave(object clave)
        {
            return Consultar($"WHERE {ColumnaClave} = @clave", Parametro("@clave", clave)).FirstOrDefault();
        }

        public int Contar()
        {
            return Convert.ToInt32(Escalar($"SELECT COUNT(*) FROM {Tabla}"));
        }

        public void Eliminar(object clave)
        {
            Ejecutar($"DELETE FROM {Tabla} WHERE {ColumnaClave} = @clave", Parametro("@clave", clave));
        }

        protected List<T> Consultar(string condicion, params MySqlParameter[] parametros)
        {
            List<T> lista = new List<T>();
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = Comando($"{Consulta} {condicion} ORDER BY {Orden}", conexion, parametros);
            using MySqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
                lista.Add(Leer(lector));
            return lista;
        }

        protected int Ejecutar(string sql, params MySqlParameter[] parametros)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = Comando(sql, conexion, parametros);
            return comando.ExecuteNonQuery();
        }

        protected object Escalar(string sql, params MySqlParameter[] parametros)
        {
            using MySqlConnection conexion = bd.Abrir();
            using MySqlCommand comando = Comando(sql, conexion, parametros);
            return comando.ExecuteScalar();
        }

        protected static MySqlParameter Parametro(string nombre, object valor)
        {
            return new MySqlParameter(nombre, valor);
        }

        private static MySqlCommand Comando(string sql, MySqlConnection conexion, MySqlParameter[] parametros)
        {
            MySqlCommand comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddRange(parametros);
            return comando;
        }
    }
}
