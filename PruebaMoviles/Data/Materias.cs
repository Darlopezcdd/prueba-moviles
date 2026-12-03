using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;

namespace PruebaMoviles.Data
{
    public class Materias
    {
        private readonly SqliteConnection _sqliteConnection;

        public Materias(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            _sqliteConnection = new SqliteConnection(cadenaConexion);
            _sqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Materias (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            EstudianteCedula TEXT NOT NULL,
                            NombreMateria TEXT NOT NULL,
                            Docente TEXT NOT NULL,
                            NotaFinal REAL NOT NULL,
                            Estado TEXT NOT NULL
                        );";
            _sqliteConnection.Execute(sql);
        }

        public Materia Insertar(Materia materia)
        {
            string sql = @"INSERT INTO Materias (EstudianteCedula, NombreMateria, Docente, NotaFinal, Estado)
                           VALUES (@EstudianteCedula, @NombreMateria, @Docente, @NotaFinal, @Estado);
                           SELECT last_insert_rowid();";

            int nuevoId = _sqliteConnection.ExecuteScalar<int>(sql, materia);
            materia.Id = nuevoId;
            return materia;
        }

        public List<Materia> Leer()
        {
            string sql = @"SELECT * FROM Materias;";
            return _sqliteConnection.Query<Materia>(sql).AsList();
        }

        public Materia? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Materias WHERE Id = @Id;";
            return _sqliteConnection.QueryFirstOrDefault<Materia>(sql, new { Id = id });
        }

        public List<Materia> LeerPorEstudiante(string cedula)
        {
            string sql = @"SELECT * FROM Materias WHERE EstudianteCedula = @Cedula;";
            return _sqliteConnection.Query<Materia>(sql, new { Cedula = cedula }).AsList();
        }

        public bool Actualizar(Materia materia)
        {
            string sql = @"UPDATE Materias
                           SET EstudianteCedula = @EstudianteCedula,
                               NombreMateria = @NombreMateria,
                               Docente = @Docente,
                               NotaFinal = @NotaFinal,
                               Estado = @Estado
                           WHERE Id = @Id;";

            return _sqliteConnection.Execute(sql, materia) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Materias WHERE Id = @Id;";
            return _sqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

        public int EliminarPorEstudiante(string cedula)
        {
            string sql = @"DELETE FROM Materias WHERE EstudianteCedula = @Cedula;";
            return _sqliteConnection.Execute(sql, new { Cedula = cedula });
        }
    }
}
