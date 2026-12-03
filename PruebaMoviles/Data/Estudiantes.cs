using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;

namespace PruebaMoviles.Data
{
    public class Estudiantes
    {
        private readonly SqliteConnection _sqliteConnection;

        public Estudiantes(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            string cadenaConexion = $"Data Source={rutaBdd}";
            _sqliteConnection = new SqliteConnection(cadenaConexion);
            _sqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Estudiantes (
                            Cedula TEXT PRIMARY KEY,
                            Nombre TEXT NOT NULL,
                            Apellido TEXT NOT NULL,
                            Semestre INTEGER NOT NULL,
                            Promedio REAL NOT NULL,
                            Carrera TEXT NOT NULL
                        );";
            _sqliteConnection.Execute(sql);
        }

        public bool ExisteCedula(string cedula)
        {
            string sql = @"SELECT COUNT(1) FROM Estudiantes WHERE Cedula = @Cedula;";
            return _sqliteConnection.ExecuteScalar<int>(sql, new { Cedula = cedula }) > 0;
        }

        public Estudiante Insertar(Estudiante estudiante)
        {
            string sql = @"INSERT INTO Estudiantes (Cedula, Nombre, Apellido, Semestre, Promedio, Carrera)
                           VALUES (@Cedula, @Nombre, @Apellido, @Semestre, @Promedio, @Carrera);";

            _sqliteConnection.Execute(sql, estudiante);
            return estudiante;
        }

        public List<Estudiante> Leer()
        {
            string sql = @"SELECT * FROM Estudiantes;";
            return _sqliteConnection.Query<Estudiante>(sql).AsList();
        }

        public Estudiante? LeerPorCedula(string cedula)
        {
            string sql = @"SELECT * FROM Estudiantes WHERE Cedula = @Cedula;";
            return _sqliteConnection.QueryFirstOrDefault<Estudiante>(sql, new { Cedula = cedula });
        }

        public List<Estudiante> LeerPorCarrera(string carrera)
        {
            string sql = @"SELECT * FROM Estudiantes WHERE Carrera LIKE @Carrera;";
            return _sqliteConnection.Query<Estudiante>(sql, new { Carrera = $"%{carrera}%" }).AsList();
        }

        public bool Actualizar(Estudiante estudiante)
        {
            string sql = @"UPDATE Estudiantes
                           SET Nombre = @Nombre,
                               Apellido = @Apellido,
                               Semestre = @Semestre,
                               Promedio = @Promedio,
                               Carrera = @Carrera
                           WHERE Cedula = @Cedula;";

            return _sqliteConnection.Execute(sql, estudiante) > 0;
        }

        public int ActualizarCarrera(string carreraAnterior, string carreraNueva)
        {
            string sql = @"UPDATE Estudiantes
                           SET Carrera = @CarreraNueva
                           WHERE Carrera = @CarreraAnterior;";

            return _sqliteConnection.Execute(sql, new
            {
                CarreraAnterior = carreraAnterior,
                CarreraNueva = carreraNueva
            });
        }

        public bool Eliminar(string cedula)
        {
            string sql = @"DELETE FROM Estudiantes WHERE Cedula = @Cedula;";
            return _sqliteConnection.Execute(sql, new { Cedula = cedula }) > 0;
        }
    }
}
