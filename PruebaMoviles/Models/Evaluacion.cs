namespace PruebaMoviles.Models
{
    public class Evaluacion
    {
        public int Id { get; set; }
        public int MateriaId { get; set; }
        public string Parcial { get; set; } = string.Empty;
        public double Examenes { get; set; }
        public double Pruebas { get; set; }
        public double Tareas { get; set; }
        public double Foros { get; set; }
        public double NotaTotal { get; set; }
        public string Estado { get; set; } = string.Empty;

        public string Desglose => $"Ex(30%): {Examenes:0.0} | Pr(30%): {Pruebas:0.0} | Ta(30%): {Tareas:0.0} | Fo(10%): {Foros:0.0}";
        public string ResumenTotal => $"{Parcial} — Total: {NotaTotal:0.00} ({Estado})";
    }
}
