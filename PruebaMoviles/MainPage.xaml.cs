using System.Globalization;
using PruebaMoviles.Data;
using PruebaMoviles.Models;

namespace PruebaMoviles
{
    public partial class MainPage : ContentPage
    {
        private const string NombreBaseDatos = "gestion_utn.db";
        private readonly Estudiantes _estudiantes;
        private readonly Materias _materias;

        public MainPage() : this(null, null)
        {
        }

        public MainPage(Estudiante? estudiante, string? carreraPorDefecto = null)
        {
            InitializeComponent();
            _estudiantes = new Estudiantes(NombreBaseDatos);
            _materias = new Materias(NombreBaseDatos);

            if (estudiante != null)
            {
                // modo edicion: la cedula es la clave primaria (solo lectura)
                CedulaEntry.Text = estudiante.Cedula;
                CedulaEntry.IsReadOnly = true;
                CedulaEntry.Opacity = 0.7;
                NombreEntry.Text = estudiante.Nombre;
                ApellidoEntry.Text = estudiante.Apellido;
                SemestreEntry.Text = estudiante.Semestre.ToString();
                PromedioEntry.Text = estudiante.Promedio.ToString(CultureInfo.InvariantCulture);
                CarreraEntry.Text = estudiante.Carrera;
                CargarMateriasDelEstudiante(estudiante.Cedula);
            }
            else
            {
                // modo creacion
                LimpiarFormulario(carreraPorDefecto);
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(cedula))
            {
                CargarMateriasDelEstudiante(cedula);
            }
        }

        private void CargarMateriasDelEstudiante(string cedula)
        {
            List<Materia> lista = _materias.LeerPorEstudiante(cedula);
            MateriasCollectionView.ItemsSource = lista;
            MateriasHeaderLabel.Text = $"Materias del estudiante ({lista.Count}):";
        }

        private static bool TryParseDouble(string? texto, out double valor)
        {
            string limpio = (texto ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        private static bool EsCedulaValida(string cedula)
        {
            return !string.IsNullOrWhiteSpace(cedula) && cedula.All(char.IsDigit);
        }

        private void LimpiarFormulario(string? carreraPorDefecto = null)
        {
            CedulaEntry.Text = string.Empty;
            CedulaEntry.IsReadOnly = false;
            CedulaEntry.Opacity = 1.0;
            NombreEntry.Text = string.Empty;
            ApellidoEntry.Text = string.Empty;
            SemestreEntry.Text = string.Empty;
            PromedioEntry.Text = string.Empty;
            CarreraEntry.Text = carreraPorDefecto ?? string.Empty;
            MateriasCollectionView.ItemsSource = new List<Materia>();
            MateriasHeaderLabel.Text = "Materias del estudiante (0):";
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;

                if (!EsCedulaValida(cedula))
                {
                    await DisplayAlertAsync("Validación", "Ingrese una cédula válida (solo dígitos).", "OK");
                    return;
                }

                if (_estudiantes.ExisteCedula(cedula))
                {
                    await DisplayAlertAsync("Validación", $"Ya existe un estudiante registrado con la cédula {cedula}.", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombreEntry.Text) || string.IsNullOrWhiteSpace(ApellidoEntry.Text))
                {
                    await DisplayAlertAsync("Validación", "Ingrese el nombre y apellido del estudiante.", "OK");
                    return;
                }

                if (!int.TryParse(SemestreEntry.Text?.Trim(), out int semestre) || semestre < 1 || semestre > 12)
                {
                    await DisplayAlertAsync("Validación", "El semestre debe ser un número entre 1 y 12.", "OK");
                    return;
                }

                if (!TryParseDouble(PromedioEntry.Text, out double promedio) || promedio < 0 || promedio > 10)
                {
                    await DisplayAlertAsync("Validación", "El promedio debe estar entre 0 y 10.", "OK");
                    return;
                }

                _estudiantes.Insertar(new Estudiante
                {
                    Cedula = cedula,
                    Nombre = NombreEntry.Text.Trim(),
                    Apellido = ApellidoEntry.Text.Trim(),
                    Semestre = semestre,
                    Promedio = promedio,
                    Carrera = CarreraEntry.Text?.Trim() ?? string.Empty
                });

                CedulaEntry.IsReadOnly = true;
                CedulaEntry.Opacity = 0.7;
                CargarMateriasDelEstudiante(cedula);
                await DisplayAlertAsync("Éxito", "Estudiante creado con éxito.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al crear el estudiante. " + ex.Message, "OK");
            }
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;

                if (!EsCedulaValida(cedula))
                {
                    await DisplayAlertAsync("Validación", "Ingrese una cédula válida para buscar.", "OK");
                    return;
                }

                Estudiante? estudiante = _estudiantes.LeerPorCedula(cedula);
                if (estudiante != null)
                {
                    CedulaEntry.Text = estudiante.Cedula;
                    CedulaEntry.IsReadOnly = true;
                    CedulaEntry.Opacity = 0.7;
                    NombreEntry.Text = estudiante.Nombre;
                    ApellidoEntry.Text = estudiante.Apellido;
                    SemestreEntry.Text = estudiante.Semestre.ToString();
                    PromedioEntry.Text = estudiante.Promedio.ToString(CultureInfo.InvariantCulture);
                    CarreraEntry.Text = estudiante.Carrera;
                    CargarMateriasDelEstudiante(estudiante.Cedula);
                }
                else
                {
                    await DisplayAlertAsync("Información", "Estudiante no encontrado.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al leer el estudiante. " + ex.Message, "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;

                if (!EsCedulaValida(cedula))
                {
                    await DisplayAlertAsync("Validación", "Ingrese una cédula válida para actualizar.", "OK");
                    return;
                }

                if (!int.TryParse(SemestreEntry.Text?.Trim(), out int semestre) || semestre < 1 || semestre > 12)
                {
                    await DisplayAlertAsync("Validación", "El semestre debe ser un número entre 1 y 12.", "OK");
                    return;
                }

                if (!TryParseDouble(PromedioEntry.Text, out double promedio) || promedio < 0 || promedio > 10)
                {
                    await DisplayAlertAsync("Validación", "El promedio debe estar entre 0 y 10.", "OK");
                    return;
                }

                bool actualizado = _estudiantes.Actualizar(new Estudiante
                {
                    Cedula = cedula,
                    Nombre = NombreEntry.Text?.Trim() ?? string.Empty,
                    Apellido = ApellidoEntry.Text?.Trim() ?? string.Empty,
                    Semestre = semestre,
                    Promedio = promedio,
                    Carrera = CarreraEntry.Text?.Trim() ?? string.Empty
                });

                if (actualizado)
                    await DisplayAlertAsync("Éxito", "Estudiante actualizado con éxito.", "OK");
                else
                    await DisplayAlertAsync("Información", "No se encontró un estudiante con esa cédula.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al actualizar el estudiante. " + ex.Message, "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;

                if (!EsCedulaValida(cedula))
                {
                    await DisplayAlertAsync("Validación", "Ingrese una cédula válida para borrar.", "OK");
                    return;
                }

                bool confirmar = await DisplayAlertAsync(
                    "Confirmar",
                    $"¿Seguro que desea eliminar al estudiante con cédula {cedula} y sus materias asociadas?",
                    "Sí, eliminar",
                    "Cancelar");

                if (!confirmar) return;

                bool eliminado = _estudiantes.Eliminar(cedula);
                if (eliminado)
                {
                    _materias.EliminarPorEstudiante(cedula);
                    LimpiarFormulario();
                    await DisplayAlertAsync("Éxito", "Estudiante eliminado con éxito.", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Información", "No se pudo eliminar el estudiante.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al borrar el estudiante. " + ex.Message, "OK");
            }
        }

        private async void MateriasCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Materia materiaSeleccionada)
            {
                return;
            }

            MateriasCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new MateriaPage(materiaSeleccionada));
        }

        private async void cmdNuevaMateria_Clicked(object? sender, EventArgs e)
        {
            string cedula = CedulaEntry.Text?.Trim() ?? string.Empty;
            if (!EsCedulaValida(cedula) || !_estudiantes.ExisteCedula(cedula))
            {
                await DisplayAlertAsync("Validación", "Primero guarde o cargue un estudiante válido para asignarle materias.", "OK");
                return;
            }

            await Navigation.PushAsync(new MateriaPage(null, cedula));
        }

        private void cmdLimpiar_Clicked(object? sender, EventArgs e)
        {
            LimpiarFormulario(CarreraEntry.Text?.Trim());
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
