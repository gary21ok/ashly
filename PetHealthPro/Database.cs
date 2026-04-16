using Microsoft.Data.Sqlite;
using System.Data;

namespace PetHealthPro
{
    public static class Database
    {
        private const string ConnectionString = "Data Source=PetHealthPro.db";

        public static SqliteConnection ObtenerConexion()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static void Inicializar()
        {
            using var conexion = ObtenerConexion();
            conexion.Open();

            string sql = @"
            CREATE TABLE IF NOT EXISTS Mascotas (
                IdMascota INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Especie TEXT NOT NULL,
                CodigoChip TEXT NOT NULL,
                Raza TEXT NOT NULL,
                Edad INTEGER NOT NULL,
                ContactoDueno TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Servicios (
                IdServicio INTEGER PRIMARY KEY AUTOINCREMENT,
                NombreServicio TEXT NOT NULL,
                CodigoServicio TEXT NOT NULL,
                Costo REAL NOT NULL,
                Veterinario TEXT NOT NULL,
                Turno TEXT NOT NULL,
                Consultorio TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Consultas (
                IdConsulta INTEGER PRIMARY KEY AUTOINCREMENT,
                IdMascota INTEGER NOT NULL,
                IdServicio INTEGER NOT NULL,
                Peso REAL NOT NULL,
                Temperatura REAL NOT NULL,
                DiagnosticoFinal TEXT NOT NULL,
                Observaciones TEXT NOT NULL
            );";

            using var comando = new SqliteCommand(sql, conexion);
            comando.ExecuteNonQuery();
        }

        public static int EjecutarComando(string sql, params SqliteParameter[] parametros)
        {
            using var conexion = ObtenerConexion();
            conexion.Open();

            using var comando = new SqliteCommand(sql, conexion);
            comando.Parameters.AddRange(parametros);

            return comando.ExecuteNonQuery();
        }

        public static DataTable EjecutarConsulta(string sql)
        {
            using var conexion = ObtenerConexion();
            conexion.Open();

            using var comando = new SqliteCommand(sql, conexion);
            using var lector = comando.ExecuteReader();

            DataTable tabla = new DataTable();
            tabla.Load(lector);

            return tabla;
        }
    }
}