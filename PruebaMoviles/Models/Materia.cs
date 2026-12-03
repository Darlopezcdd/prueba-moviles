namespace PruebaMoviles.Models
{
    public class Materia
    {
        public int Id { get; set; }
        public string EstudianteCedula { get; set; } = string.Empty;
        public string NombreMateria { get; set; } = string.Empty;
        public string Docente { get; set; } = string.Empty;
        public double NotaFinal { get; set; }
        public string Estado { get; set; } = string.Empty;

        public string Detalle => $"Docente: {Docente} | Nota: {NotaFinal:0.00} | {Estado}";
    }
}
