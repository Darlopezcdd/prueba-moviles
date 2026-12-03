using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;

namespace PruebaMoviles.Data
{
    public class Evaluaciones
    {
        private readonly SqliteConnection _sqliteConnection;

        public Evaluaciones(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            _sqliteConnection = new SqliteConnection(cadenaConexion);
            _sqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Evaluaciones (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            MateriaId INTEGER NOT NULL,
                            Parcial TEXT NOT NULL,
                            Examenes REAL NOT NULL,
                            Pruebas REAL NOT NULL,
                            Tareas REAL NOT NULL,
                            Foros REAL NOT NULL,
                            NotaTotal REAL NOT NULL,
                            Estado TEXT NOT NULL
                        );";
            _sqliteConnection.Execute(sql);
        }

        public static double CalcularNotaTotal(double examenes, double pruebas, double tareas, double foros)
        {
            return Math.Round((examenes * 0.30) + (pruebas * 0.30) + (tareas * 0.30) + (foros * 0.10), 2);
        }

        public Evaluacion Insertar(Evaluacion evaluacion)
        {
            string sql = @"INSERT INTO Evaluaciones (MateriaId, Parcial, Examenes, Pruebas, Tareas, Foros, NotaTotal, Estado)
                           VALUES (@MateriaId, @Parcial, @Examenes, @Pruebas, @Tareas, @Foros, @NotaTotal, @Estado);
                           SELECT last_insert_rowid();";

            int nuevoId = _sqliteConnection.ExecuteScalar<int>(sql, evaluacion);
            evaluacion.Id = nuevoId;
            return evaluacion;
        }

        public List<Evaluacion> Leer()
        {
            string sql = @"SELECT * FROM Evaluaciones;";
            return _sqliteConnection.Query<Evaluacion>(sql).AsList();
        }

        public Evaluacion? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Evaluaciones WHERE Id = @Id;";
            return _sqliteConnection.QueryFirstOrDefault<Evaluacion>(sql, new { Id = id });
        }

        public List<Evaluacion> LeerPorMateria(int materiaId)
        {
            string sql = @"SELECT * FROM Evaluaciones WHERE MateriaId = @MateriaId;";
            return _sqliteConnection.Query<Evaluacion>(sql, new { MateriaId = materiaId }).AsList();
        }

        public bool Actualizar(Evaluacion evaluacion)
        {
            string sql = @"UPDATE Evaluaciones
                           SET MateriaId = @MateriaId,
                               Parcial = @Parcial,
                               Examenes = @Examenes,
                               Pruebas = @Pruebas,
                               Tareas = @Tareas,
                               Foros = @Foros,
                               NotaTotal = @NotaTotal,
                               Estado = @Estado
                           WHERE Id = @Id;";

            return _sqliteConnection.Execute(sql, evaluacion) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Evaluaciones WHERE Id = @Id;";
            return _sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

        public int EliminarPorMateria(int materiaId)
        {
            string sql = @"DELETE FROM Evaluaciones WHERE MateriaId = @MateriaId;";
            return _sqliteConnection.Execute(sql, new { MateriaId = materiaId });
        }
    }
}
