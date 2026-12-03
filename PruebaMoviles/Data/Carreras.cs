using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;

namespace PruebaMoviles.Data
{
    public class Carreras
    {
        private readonly SqliteConnection _sqliteConnection;










        public Carreras(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            _sqliteConnection = new SqliteConnection(cadenaConexion);
            _sqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Carreras (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Facultad TEXT NOT NULL,
                            Observaciones TEXT NOT NULL
                        );";
            _sqliteConnection.Execute(sql);
        }

        public Carrera Insertar(Carrera carrera)
        {
            string sql = @"INSERT INTO Carreras (Nombre, Facultad, Observaciones)
                           VALUES (@Nombre, @Facultad, @Observaciones);
                           SELECT last_insert_rowid();";

            int nuevoId = _sqliteConnection.ExecuteScalar<int>(sql, carrera);
            carrera.Id = nuevoId;
            return carrera;
        }

        public List<Carrera> Leer()
        {
            string sql = @"SELECT * FROM Carreras;";
            return _sqliteConnection.Query<Carrera>(sql).AsList();
        }

        public Carrera? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Carreras WHERE Id = @Id;";
            return _sqliteConnection.QueryFirstOrDefault<Carrera>(sql, new { Id = id });
        }

        public Carrera? LeerPorNombre(string nombre)
        {
            string sql = @"SELECT * FROM Carreras WHERE Nombre LIKE @Nombre LIMIT 1;";
            return _sqliteConnection.QueryFirstOrDefault<Carrera>(sql, new { Nombre = $"%{nombre}%" });
        }

        public bool Actualizar(Carrera carrera)
        {
            string sql = @"UPDATE Carreras
                           SET Nombre = @Nombre,
                               Facultad = @Facultad,
                               Observaciones = @Observaciones
                           WHERE Id = @Id;";

            return _sqliteConnection.Execute(sql, carrera) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Carreras WHERE Id = @Id;";
            return _sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
