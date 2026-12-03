using System.Globalization;
using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles;

public partial class MateriaPage : ContentPage
{
    private const string NombreBaseDatos = "gestion_utn.db";
    private readonly Materias _materias;
    private readonly Evaluaciones _evaluaciones;

    public MateriaPage() : this(null, null)
    {
    }

    public MateriaPage(Materia? materia, string? estudianteCedulaPorDefecto = null)
    {
        InitializeComponent();
        _materias = new Materias(NombreBaseDatos);
        _evaluaciones = new Evaluaciones(NombreBaseDatos);

        if (materia != null)
        {
            IdEntry.Text = materia.Id.ToString();
            EstudianteCedulaEntry.Text = materia.EstudianteCedula;
            EstudianteCedulaEntry.IsReadOnly = true;
            EstudianteCedulaEntry.Opacity = 0.7;
            NombreMateriaEntry.Text = materia.NombreMateria;
            DocenteEntry.Text = materia.Docente;
            NotaFinalEntry.Text = materia.NotaFinal.ToString(CultureInfo.InvariantCulture);
            EstadoEntry.Text = materia.Estado;
            CargarEvaluaciones(materia.Id, sincronizarNota: false);
        }
        else
        {
            IdEntry.Text = string.Empty;
            EstudianteCedulaEntry.Text = estudianteCedulaPorDefecto ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(estudianteCedulaPorDefecto))
            {
                EstudianteCedulaEntry.IsReadOnly = true;
                EstudianteCedulaEntry.Opacity = 0.7;
            }
            NombreMateriaEntry.Text = string.Empty;
            DocenteEntry.Text = string.Empty;
            NotaFinalEntry.Text = "0";
            EstadoEntry.Text = string.Empty;
            EvaluacionesCollectionView.ItemsSource = new List<Evaluacion>();
            EvaluacionesHeaderLabel.Text = "Evaluaciones 30/30/30/10 (0):";
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (int.TryParse(IdEntry.Text?.Trim(), out int materiaId))
        {
            CargarEvaluaciones(materiaId, sincronizarNota: true);
        }
    }

    private void CargarEvaluaciones(int materiaId, bool sincronizarNota)
    {
        List<Evaluacion> lista = _evaluaciones.LeerPorMateria(materiaId);
        EvaluacionesCollectionView.ItemsSource = lista;
        EvaluacionesHeaderLabel.Text = $"Evaluaciones 30/30/30/10 ({lista.Count}):";

        if (sincronizarNota && lista.Count > 0)
        {
            double promedio = Math.Round(lista.Average(ev => ev.NotaTotal), 2);
            string estado = CalcularEstado(promedio);
            NotaFinalEntry.Text = promedio.ToString(CultureInfo.InvariantCulture);
            EstadoEntry.Text = estado;

            Materia? actual = _materias.LeerPorId(materiaId);
            if (actual != null)
            {
                actual.NotaFinal = promedio;
                actual.Estado = estado;
                _materias.Actualizar(actual);
            }
        }
    }

    private static bool TryParseDouble(string? texto, out double valor)
    {
        string limpio = (texto ?? string.Empty).Trim().Replace(',', '.');
        return double.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
    }

    private static string CalcularEstado(double nota) => nota >= 7.0 ? "Aprobado" : "Reprobado";

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            string cedula = EstudianteCedulaEntry.Text?.Trim() ?? string.Empty;
            string nombreMateria = NombreMateriaEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cedula))
            {
                await DisplayAlertAsync("Validación", "Ingrese la cédula del estudiante.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreMateria))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre de la materia.", "OK");
                return;
            }

            string textoNota = string.IsNullOrWhiteSpace(NotaFinalEntry.Text) ? "0" : NotaFinalEntry.Text;
            if (!TryParseDouble(textoNota, out double nota) || nota < 0 || nota > 10)
            {
                await DisplayAlertAsync("Validación", "La nota final debe estar entre 0 y 10.", "OK");
                return;
            }

            string estado = CalcularEstado(nota);
            var nueva = _materias.Insertar(new Materia
            {
                EstudianteCedula = cedula,
                NombreMateria = nombreMateria,
                Docente = DocenteEntry.Text?.Trim() ?? string.Empty,
                NotaFinal = nota,
                Estado = estado
            });

            IdEntry.Text = nueva.Id.ToString();
            EstadoEntry.Text = estado;
            CargarEvaluaciones(nueva.Id, sincronizarNota: false);
            await DisplayAlertAsync("Éxito", $"Materia creada con éxito ({estado}). Ahora puede agregar sus evaluaciones 30/30/30/10.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear la materia. " + ex.Message, "OK");
        }
    }

    private async void cmdLeer_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id numérico válido.", "OK");
                return;
            }

            Materia? materia = _materias.LeerPorId(id);
            if (materia != null)
            {
                EstudianteCedulaEntry.Text = materia.EstudianteCedula;
                NombreMateriaEntry.Text = materia.NombreMateria;
                DocenteEntry.Text = materia.Docente;
                NotaFinalEntry.Text = materia.NotaFinal.ToString(CultureInfo.InvariantCulture);
                EstadoEntry.Text = materia.Estado;
                CargarEvaluaciones(materia.Id, sincronizarNota: false);
            }
            else
            {
                await DisplayAlertAsync("Información", "Materia no encontrada.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al leer la materia. " + ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id numérico válido.", "OK");
                return;
            }

            if (!TryParseDouble(NotaFinalEntry.Text, out double nota) || nota < 0 || nota > 10)
            {
                await DisplayAlertAsync("Validación", "La nota final debe estar entre 0 y 10.", "OK");
                return;
            }

            string estado = CalcularEstado(nota);
            bool actualizada = _materias.Actualizar(new Materia
            {
                Id = id,
                EstudianteCedula = EstudianteCedulaEntry.Text?.Trim() ?? string.Empty,
                NombreMateria = NombreMateriaEntry.Text?.Trim() ?? string.Empty,
                Docente = DocenteEntry.Text?.Trim() ?? string.Empty,
                NotaFinal = nota,
                Estado = estado
            });

            if (actualizada)
            {
                EstadoEntry.Text = estado;
                await DisplayAlertAsync("Éxito", $"Materia actualizada con éxito ({estado}).", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se encontró una materia con ese Id.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar la materia. " + ex.Message, "OK");
        }
    }

    private async void cmdBorrar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id numérico válido.", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync(
                "Confirmar",
                $"¿Seguro que desea eliminar la materia con Id {id} y sus evaluaciones asociadas?",
                "Sí, eliminar",
                "Cancelar");

            if (!confirmar) return;

            bool eliminada = _materias.Eliminar(id);
            if (eliminada)
            {
                _evaluaciones.EliminarPorMateria(id);
                IdEntry.Text = string.Empty;
                NombreMateriaEntry.Text = string.Empty;
                DocenteEntry.Text = string.Empty;
                NotaFinalEntry.Text = string.Empty;
                EstadoEntry.Text = string.Empty;
                EvaluacionesCollectionView.ItemsSource = new List<Evaluacion>();
                EvaluacionesHeaderLabel.Text = "Evaluaciones 30/30/30/10 (0):";
                await DisplayAlertAsync("Éxito", "Materia eliminada con éxito.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar la materia.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al borrar la materia. " + ex.Message, "OK");
        }
    }

    private async void EvaluacionesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Evaluacion evaluacionSeleccionada)
        {
            return;
        }

        EvaluacionesCollectionView.SelectedItem = null;
        await Navigation.PushAsync(new EvaluacionPage(evaluacionSeleccionada, evaluacionSeleccionada.MateriaId, NombreMateriaEntry.Text?.Trim() ?? string.Empty));
    }

    private async void cmdNuevaEvaluacion_Clicked(object? sender, EventArgs e)
    {
        if (!int.TryParse(IdEntry.Text?.Trim(), out int materiaId) || _materias.LeerPorId(materiaId) == null)
        {
            await DisplayAlertAsync("Validación", "Primero guarde o cargue una materia válida para registrar evaluaciones.", "OK");
            return;
        }

        await Navigation.PushAsync(new EvaluacionPage(null, materiaId, NombreMateriaEntry.Text?.Trim() ?? string.Empty));
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
