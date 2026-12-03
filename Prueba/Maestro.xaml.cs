using Prueba.Data;
using Prueba.Models;

namespace Prueba;

public partial class Maestro : ContentPage
{
    private const string NombreBaseDatos = "mantenimiento.db";
    private readonly Vehiculos _vehiculos;
    private readonly Mantenimientos _mantenimientos;
    private int _vehiculoActualId;

    public Maestro()
    {
        InitializeComponent();
        _vehiculos = new Vehiculos(NombreBaseDatos);
        _mantenimientos = new Mantenimientos(NombreBaseDatos);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarMantenimientos(mostrarAlertaSiVacio: false);
    }

    private void LimpiarCampos()
    {
        IdEntry.Text = string.Empty;
        PlacaEntry.Text = string.Empty;
        MarcaEntry.Text = string.Empty;
        ModeloEntry.Text = string.Empty;
        AnioEntry.Text = string.Empty;
        KilometrajeEntry.Text = string.Empty;
    }

    private void MostrarResumenVehiculo(Vehiculo? vehiculo)
    {
        if (vehiculo == null)
        {
            _vehiculoActualId = 0;
            VehiculoInfoLabel.Text = string.Empty;
            return;
        }

        _vehiculoActualId = vehiculo.Id;
        VehiculoInfoLabel.Text = $"Vehículo #{vehiculo.Id}: {vehiculo.Placa} - {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Anio}) | {vehiculo.KilometrajeActual} km";
    }

    private Vehiculo ConstruirVehiculoDesdeFormulario(bool incluirId)
    {
        if (string.IsNullOrWhiteSpace(PlacaEntry.Text))
        {
            throw new ArgumentException("La placa del vehículo es obligatoria.");
        }

        return new Vehiculo
        {
            Id = incluirId ? Convert.ToInt32(IdEntry.Text) : 0,
            Placa = PlacaEntry.Text.Trim().ToUpperInvariant(),
            Marca = MarcaEntry.Text?.Trim() ?? string.Empty,
            Modelo = ModeloEntry.Text?.Trim() ?? string.Empty,
            Anio = string.IsNullOrWhiteSpace(AnioEntry.Text) ? 0 : Convert.ToInt32(AnioEntry.Text),
            KilometrajeActual = string.IsNullOrWhiteSpace(KilometrajeEntry.Text) ? 0 : Convert.ToDouble(KilometrajeEntry.Text)
        };
    }

    private List<Mantenimiento> CargarMantenimientos(bool mostrarAlertaSiVacio)
    {
        int vehiculoId = int.TryParse(IdEntry.Text, out int id) && id > 0 ? id : _vehiculoActualId;

        List<Mantenimiento> lista = vehiculoId > 0
            ? _mantenimientos.LeerPorVehiculoId(vehiculoId)
            : _mantenimientos.Leer();

        MantenimientosCollectionView.ItemsSource = lista;

        if (mostrarAlertaSiVacio && lista.Count == 0)
        {
            DisplayAlertAsync("Información", "No se encontraron mantenimientos para el vehículo especificado", "OK");
        }

        return lista;
    }

    private void cmdLeer_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Vehiculo? vehiculo = null;
            bool tieneFiltro = !string.IsNullOrWhiteSpace(IdEntry.Text) || !string.IsNullOrWhiteSpace(PlacaEntry.Text);

            if (int.TryParse(IdEntry.Text, out int id) && id > 0)
            {
                vehiculo = _vehiculos.LeerPorId(id);
            }
            else if (!string.IsNullOrWhiteSpace(PlacaEntry.Text))
            {
                vehiculo = _vehiculos.LeerPorPlaca(PlacaEntry.Text.Trim());
            }

            MostrarResumenVehiculo(vehiculo);
            var mantenimientos = CargarMantenimientos(mostrarAlertaSiVacio: false);
            LimpiarCampos();

            if (vehiculo == null && tieneFiltro)
            {
                DisplayAlertAsync("Información", "No se encontró el vehículo especificado", "OK");
            }
            else if (vehiculo != null && mantenimientos.Count == 0)
            {
                DisplayAlertAsync("Información", "Vehículo encontrado, pero aún no tiene mantenimientos registrados", "OK");
            }
        }
        catch (Exception ex)
        {
            LimpiarCampos();
            DisplayAlertAsync("Error", "Error al leer el vehículo. " + ex.Message, "OK");
        }
    }

    private void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            var nuevoVehiculo = _vehiculos.Insertar(ConstruirVehiculoDesdeFormulario(incluirId: false));
            MostrarResumenVehiculo(nuevoVehiculo);
            CargarMantenimientos(mostrarAlertaSiVacio: false);
            LimpiarCampos();
            DisplayAlertAsync("Éxito", $"Vehículo creado con éxito (Id: {nuevoVehiculo.Id})", "OK");
        }
        catch (Exception ex)
        {
            LimpiarCampos();
            DisplayAlertAsync("Error", "Error al crear el vehículo. " + ex.Message, "OK");
        }
    }

    private void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id) || id <= 0)
            {
                LimpiarCampos();
                DisplayAlertAsync("Validación", "Ingrese un Id válido para actualizar", "OK");
                return;
            }

            var vehiculoActualizado = ConstruirVehiculoDesdeFormulario(incluirId: true);
            bool actualizado = _vehiculos.Actualizar(vehiculoActualizado);

            if (actualizado)
            {
                MostrarResumenVehiculo(vehiculoActualizado);
                CargarMantenimientos(mostrarAlertaSiVacio: false);
                DisplayAlertAsync("Éxito", "Vehículo actualizado con éxito", "OK");
            }
            else
            {
                DisplayAlertAsync("Información", "No se pudo actualizar el vehículo", "OK");
            }

            LimpiarCampos();
        }
        catch (Exception ex)
        {
            LimpiarCampos();
            DisplayAlertAsync("Error", "Error al actualizar el vehículo. " + ex.Message, "OK");
        }
    }

    private void cmdBorrar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id) || id <= 0)
            {
                LimpiarCampos();
                DisplayAlertAsync("Validación", "Ingrese un Id válido para borrar", "OK");
                return;
            }

            _mantenimientos.EliminarPorVehiculoId(id);
            bool eliminado = _vehiculos.Eliminar(id);

            if (eliminado)
            {
                MostrarResumenVehiculo(null);
                MantenimientosCollectionView.ItemsSource = null;
                DisplayAlertAsync("Éxito", "Vehículo y sus mantenimientos eliminados con éxito", "OK");
            }
            else
            {
                DisplayAlertAsync("Información", "No se pudo eliminar el vehículo", "OK");
            }

            LimpiarCampos();
        }
        catch (Exception ex)
        {
            LimpiarCampos();
            DisplayAlertAsync("Error", "Error al borrar el vehículo. " + ex.Message, "OK");
        }
    }

    private void MantenimientosCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Mantenimiento mantenimientoSeleccionado)
        {
            MantenimientosCollectionView.SelectedItem = null;
            Navigation.PushAsync(new MainPage(mantenimientoSeleccionado));
        }
    }

    private void cmdNuevoMantenimiento_Clicked(object? sender, EventArgs e)
    {
        int vehiculoId = int.TryParse(IdEntry.Text, out int id) && id > 0 ? id : _vehiculoActualId;
        Navigation.PushAsync(new MainPage(null, vehiculoId));
    }
}
