using Dapper;
using Microsoft.Data.Sqlite;
using Prueba.Models;

namespace Prueba.Data
{
    public class Mantenimientos
    {
        private readonly SqliteConnection SqliteConnection;

        public Mantenimientos(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Mantenimientos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            VehiculoId INTEGER NOT NULL,
                            Fecha TEXT NOT NULL,
                            TipoServicio TEXT NOT NULL,
                            Costo REAL NOT NULL,
                            Taller TEXT NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Mantenimiento Insertar(Mantenimiento mantenimiento)
        {
            string sql = @"INSERT INTO Mantenimientos (VehiculoId, Fecha, TipoServicio, Costo, Taller)
                           VALUES (@VehiculoId, @Fecha, @TipoServicio, @Costo, @Taller);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, mantenimiento);
            mantenimiento.Id = nuevoId;
            return mantenimiento;
        }

        public List<Mantenimiento> Leer()
        {
            string sql = @"SELECT * FROM Mantenimientos;";
            return SqliteConnection.Query<Mantenimiento>(sql).AsList();
        }

        public Mantenimiento? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Mantenimientos WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Mantenimiento>(sql, new { Id = id });
        }

        public List<Mantenimiento> LeerPorVehiculoId(int vehiculoId)
        {
            string sql = @"SELECT * FROM Mantenimientos WHERE VehiculoId = @VehiculoId;";
            return SqliteConnection.Query<Mantenimiento>(sql, new { VehiculoId = vehiculoId }).AsList();
        }

        public bool Actualizar(Mantenimiento mantenimiento)
        {
            string sql = @"UPDATE Mantenimientos
                           SET VehiculoId = @VehiculoId,
                               Fecha = @Fecha,
                               TipoServicio = @TipoServicio,
                               Costo = @Costo,
                               Taller = @Taller
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, mantenimiento) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Mantenimientos WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

        public int EliminarPorVehiculoId(int vehiculoId)
        {
            string sql = @"DELETE FROM Mantenimientos WHERE VehiculoId = @VehiculoId;";
            return SqliteConnection.Execute(sql, new { VehiculoId = vehiculoId });
        }
    }
}
