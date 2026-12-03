namespace PruebaMoviles.Models
{
    public class Estudiante
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public int Semestre { get; set; }
        public double Promedio { get; set; }
        public string Carrera { get; set; } = string.Empty;

        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
        public string Resumen => $"Cédula: {Cedula} | Semestre: {Semestre} | Promedio: {Promedio:0.00}";
    }
}
