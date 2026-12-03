using Dapper;
using Microsoft.Data.Sqlite;
using Prueba.Models;

namespace Prueba.Data
{
    public class Vehiculos
    {
        private readonly SqliteConnection SqliteConnection;

        public Vehiculos(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Vehiculos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Placa TEXT NOT NULL,
                            Marca TEXT NOT NULL,
                            Modelo TEXT NOT NULL,
                            Anio INTEGER NOT NULL,
                            KilometrajeActual REAL NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Vehiculo Insertar(Vehiculo vehiculo)
        {
            string sql = @"INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, KilometrajeActual)
                           VALUES (@Placa, @Marca, @Modelo, @Anio, @KilometrajeActual);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, vehiculo);
            vehiculo.Id = nuevoId;
            return vehiculo;
        }

        public List<Vehiculo> Leer()
        {
            string sql = @"SELECT * FROM Vehiculos;";
            return SqliteConnection.Query<Vehiculo>(sql).AsList();
        }

        public Vehiculo? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Vehiculos WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Vehiculo>(sql, new { Id = id });
        }

        public Vehiculo? LeerPorPlaca(string placa)
        {
            string sql = @"SELECT * FROM Vehiculos WHERE Placa LIKE @Placa LIMIT 1;";
            return SqliteConnection.QueryFirstOrDefault<Vehiculo>(sql, new { Placa = $"%{placa}%" });
        }

        public bool Actualizar(Vehiculo vehiculo)
        {
            string sql = @"UPDATE Vehiculos
                           SET Placa = @Placa,
                               Marca = @Marca,
                               Modelo = @Modelo,
                               Anio = @Anio,
                               KilometrajeActual = @KilometrajeActual
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, vehiculo) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Vehiculos WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
