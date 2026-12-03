using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles;

public partial class Maestro : ContentPage
{
    private const string NombreBaseDatos = "gestion_utn.db";
    private readonly Estudiantes _estudiantes;
    private readonly Carreras _carreras;

    public Maestro()
    {
        InitializeComponent();
        _estudiantes = new Estudiantes(NombreBaseDatos);
        _carreras = new Carreras(NombreBaseDatos);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!string.IsNullOrWhiteSpace(CarreraEntry.Text))
        {
            CargarEstudiantesPorCarrera(CarreraEntry.Text.Trim());
        }
    }

    private void CargarEstudiantesPorCarrera(string nombreCarrera)
    {
        List<Estudiante> listEstudiantes = _estudiantes.LeerPorCarrera(nombreCarrera);
        EstudiantesCollectionView.ItemsSource = listEstudiantes;
        EstudiantesHeaderLabel.Text = $"Estudiantes de la carrera ({listEstudiantes.Count}):";
    }

    private async void cmdLeerPorCarrera_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Carrera? carrera = null;

            if (int.TryParse(IdEntry.Text?.Trim(), out int id))
            {
                carrera = _carreras.LeerPorId(id);
            }
            else if (!string.IsNullOrWhiteSpace(CarreraEntry.Text))
            {
                carrera = _carreras.LeerPorNombre(CarreraEntry.Text.Trim());
            }

            if (carrera != null)
            {
                IdEntry.Text = carrera.Id.ToString();
                CarreraEntry.Text = carrera.Nombre;
                FacultadEntry.Text = carrera.Facultad;
                ObservacionesEntry.Text = carrera.Observaciones;

                List<Estudiante> listEstudiantes = _estudiantes.LeerPorCarrera(carrera.Nombre);
                EstudiantesCollectionView.ItemsSource = listEstudiantes;
                EstudiantesHeaderLabel.Text = $"Estudiantes de la carrera ({listEstudiantes.Count}):";

                if (listEstudiantes.Count == 0)
                {
                    await DisplayAlertAsync("Información", "Carrera encontrada, pero no tiene estudiantes asociados.", "OK");
                }
            }
            else if (!string.IsNullOrWhiteSpace(CarreraEntry.Text))
            {
                List<Estudiante> listEstudiantes = _estudiantes.LeerPorCarrera(CarreraEntry.Text.Trim());
                EstudiantesCollectionView.ItemsSource = listEstudiantes;
                EstudiantesHeaderLabel.Text = $"Estudiantes de la carrera ({listEstudiantes.Count}):";

                if (listEstudiantes.Count == 0)
                {
                    await DisplayAlertAsync("Información", "No se encontró la carrera ni estudiantes con ese criterio.", "OK");
                }
            }
            else
            {
                await DisplayAlertAsync("Información", "Ingrese un Id o un nombre de carrera para buscar.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al leer la carrera. " + ex.Message, "OK");
        }
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            string nombre = CarreraEntry.Text?.Trim() ?? string.Empty;
            string facultad = FacultadEntry.Text?.Trim() ?? string.Empty;
            string observaciones = ObservacionesEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre de la carrera.", "OK");
                return;
            }

            var nueva = _carreras.Insertar(new Carrera
            {
                Nombre = nombre,
                Facultad = facultad,
                Observaciones = observaciones
            });

            IdEntry.Text = nueva.Id.ToString();
            CargarEstudiantesPorCarrera(nueva.Nombre);
            await DisplayAlertAsync("Éxito", "Carrera creada con éxito.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear la carrera. " + ex.Message, "OK");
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

            string nombre = CarreraEntry.Text?.Trim() ?? string.Empty;
            string facultad = FacultadEntry.Text?.Trim() ?? string.Empty;
            string observaciones = ObservacionesEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre de la carrera.", "OK");
                return;
            }

            Carrera? anterior = _carreras.LeerPorId(id);

            bool actualizada = _carreras.Actualizar(new Carrera
            {
                Id = id,
                Nombre = nombre,
                Facultad = facultad,
                Observaciones = observaciones
            });

            if (actualizada)
            {
                if (anterior != null && !string.Equals(anterior.Nombre, nombre, StringComparison.Ordinal))
                {
                    _estudiantes.ActualizarCarrera(anterior.Nombre, nombre);
                }

                CargarEstudiantesPorCarrera(nombre);
                await DisplayAlertAsync("Éxito", "Carrera actualizada con éxito.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se encontró una carrera con ese Id.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar la carrera. " + ex.Message, "OK");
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
                $"¿Seguro que desea eliminar la carrera con Id {id}?",
                "Sí, eliminar",
                "Cancelar");

            if (!confirmar) return;

            bool eliminada = _carreras.Eliminar(id);
            if (eliminada)
            {
                LimpiarFormulario();
                await DisplayAlertAsync("Éxito", "Carrera eliminada con éxito.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar la carrera.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al borrar la carrera. " + ex.Message, "OK");
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        IdEntry.Text = string.Empty;
        CarreraEntry.Text = string.Empty;
        FacultadEntry.Text = string.Empty;
        ObservacionesEntry.Text = string.Empty;
        EstudiantesCollectionView.ItemsSource = new List<Estudiante>();
        EstudiantesHeaderLabel.Text = "Estudiantes de la carrera (0):";
    }

    private async void EstudiantesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Estudiante estudianteSeleccionado)
        {
            return;
        }

        EstudiantesCollectionView.SelectedItem = null;
        await Navigation.PushAsync(new MainPage(estudianteSeleccionado));
    }

    private async void cmdNuevoEstudiante_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage(null, CarreraEntry.Text?.Trim()));
    }
}
