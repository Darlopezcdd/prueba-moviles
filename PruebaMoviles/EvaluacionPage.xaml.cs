using System.Globalization;
using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles;

public partial class EvaluacionPage : ContentPage
{
    private const string NombreBaseDatos = "gestion_utn.db";
    private readonly Evaluaciones _evaluaciones;
    private readonly int _materiaId;

    public EvaluacionPage() : this(null, 0, string.Empty)
    {
    }

    public EvaluacionPage(Evaluacion? evaluacion, int materiaId, string nombreMateria)
    {
        InitializeComponent();
        _evaluaciones = new Evaluaciones(NombreBaseDatos);
        _materiaId = evaluacion?.MateriaId ?? materiaId;
        MateriaTituloLabel.Text = string.IsNullOrWhiteSpace(nombreMateria)
            ? $"Materia Id: {_materiaId}"
            : $"Materia: {nombreMateria}";

        if (evaluacion != null)
        {
            IdEntry.Text = evaluacion.Id.ToString();
            ParcialEntry.Text = evaluacion.Parcial;
            ExamenesEntry.Text = evaluacion.Examenes.ToString(CultureInfo.InvariantCulture);
            PruebasEntry.Text = evaluacion.Pruebas.ToString(CultureInfo.InvariantCulture);
            TareasEntry.Text = evaluacion.Tareas.ToString(CultureInfo.InvariantCulture);
            ForosEntry.Text = evaluacion.Foros.ToString(CultureInfo.InvariantCulture);
            ActualizarVistaPrevia(evaluacion.NotaTotal, evaluacion.Estado);
        }
        else
        {
            IdEntry.Text = string.Empty;
            ParcialEntry.Text = "Parcial 1";
            ExamenesEntry.Text = string.Empty;
            PruebasEntry.Text = string.Empty;
            TareasEntry.Text = string.Empty;
            ForosEntry.Text = string.Empty;
        }
    }

    private static bool TryParseNota(string? texto, out double valor)
    {
        string limpio = (texto ?? string.Empty).Trim().Replace(',', '.');
        return double.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out valor)
               && valor >= 0 && valor <= 10;
    }

    private static string CalcularEstado(double nota) => nota >= 7.0 ? "Aprobado" : "Reprobado";

    private void ActualizarVistaPrevia(double total, string estado)
    {
        NotaTotalLabel.Text = $"Nota Total: {total:0.00} / 10";
        EstadoLabel.Text = $"Estado: {estado}";
    }

    private void Nota_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (TryParseNota(ExamenesEntry.Text, out double ex) &&
            TryParseNota(PruebasEntry.Text, out double pr) &&
            TryParseNota(TareasEntry.Text, out double ta) &&
            TryParseNota(ForosEntry.Text, out double fo))
        {
            double total = Evaluaciones.CalcularNotaTotal(ex, pr, ta, fo);
            ActualizarVistaPrevia(total, CalcularEstado(total));
        }
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            string parcial = ParcialEntry.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(parcial))
            {
                await DisplayAlertAsync("Validación", "Ingrese el parcial o periodo (ej. Parcial 1).", "OK");
                return;
            }

            if (!TryParseNota(ExamenesEntry.Text, out double ex) ||
                !TryParseNota(PruebasEntry.Text, out double pr) ||
                !TryParseNota(TareasEntry.Text, out double ta) ||
                !TryParseNota(ForosEntry.Text, out double fo))
            {
                await DisplayAlertAsync("Validación", "Exámenes, Pruebas, Tareas y Foros deben ser valores entre 0 y 10.", "OK");
                return;
            }

            double total = Evaluaciones.CalcularNotaTotal(ex, pr, ta, fo);
            string estado = CalcularEstado(total);

            var nueva = _evaluaciones.Insertar(new Evaluacion
            {
                MateriaId = _materiaId,
                Parcial = parcial,
                Examenes = ex,
                Pruebas = pr,
                Tareas = ta,
                Foros = fo,
                NotaTotal = total,
                Estado = estado
            });

            IdEntry.Text = nueva.Id.ToString();
            ActualizarVistaPrevia(total, estado);
            await DisplayAlertAsync("Éxito", $"Evaluación guardada. Nota Total: {total:0.00} ({estado}).", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar la evaluación. " + ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id válido para actualizar.", "OK");
                return;
            }

            if (!TryParseNota(ExamenesEntry.Text, out double ex) ||
                !TryParseNota(PruebasEntry.Text, out double pr) ||
                !TryParseNota(TareasEntry.Text, out double ta) ||
                !TryParseNota(ForosEntry.Text, out double fo))
            {
                await DisplayAlertAsync("Validación", "Exámenes, Pruebas, Tareas y Foros deben ser valores entre 0 y 10.", "OK");
                return;
            }

            double total = Evaluaciones.CalcularNotaTotal(ex, pr, ta, fo);
            string estado = CalcularEstado(total);

            bool ok = _evaluaciones.Actualizar(new Evaluacion
            {
                Id = id,
                MateriaId = _materiaId,
                Parcial = ParcialEntry.Text?.Trim() ?? string.Empty,
                Examenes = ex,
                Pruebas = pr,
                Tareas = ta,
                Foros = fo,
                NotaTotal = total,
                Estado = estado
            });

            if (ok)
            {
                ActualizarVistaPrevia(total, estado);
                await DisplayAlertAsync("Éxito", $"Evaluación actualizada. Nota Total: {total:0.00} ({estado}).", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se encontró una evaluación con ese Id.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar la evaluación. " + ex.Message, "OK");
        }
    }

    private async void cmdBorrar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id válido para borrar.", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync(
                "Confirmar",
                $"¿Seguro que desea eliminar la evaluación con Id {id}?",
                "Sí, eliminar",
                "Cancelar");

            if (!confirmar) return;

            if (_evaluaciones.Eliminar(id))
            {
                IdEntry.Text = string.Empty;
                ExamenesEntry.Text = string.Empty;
                PruebasEntry.Text = string.Empty;
                TareasEntry.Text = string.Empty;
                ForosEntry.Text = string.Empty;
                ActualizarVistaPrevia(0, "—");
                await DisplayAlertAsync("Éxito", "Evaluación eliminada con éxito.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar la evaluación.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al borrar la evaluación. " + ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
