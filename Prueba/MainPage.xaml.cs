using Prueba.Data;
using Prueba.Models;

namespace Prueba
{
    public partial class MainPage : ContentPage
    {
        private const string NombreBaseDatos = "mantenimiento.db";
        private readonly Mantenimientos _mantenimientos;

        public MainPage() : this(null)
        {
        }

        public MainPage(Mantenimiento? mantenimiento, int vehiculoId = 0)
        {
            InitializeComponent();
            _mantenimientos = new Mantenimientos(NombreBaseDatos);

            if (mantenimiento != null)
            {
                // modo edicion
                CargarFormulario(mantenimiento);
            }
            else
            {
                // modo creacion
                LimpiarFormulario();
                if (vehiculoId > 0)
                {
                    VehiculoIdEntry.Text = vehiculoId.ToString();
                }
                FechaEntry.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        private void CargarFormulario(Mantenimiento mantenimiento)
        {
            IdEntry.Text = mantenimiento.Id.ToString();
            VehiculoIdEntry.Text = mantenimiento.VehiculoId.ToString();
            FechaEntry.Text = mantenimiento.Fecha;
            TipoServicioEntry.Text = mantenimiento.TipoServicio;
            CostoEntry.Text = mantenimiento.Costo.ToString();
            TallerEntry.Text = mantenimiento.Taller;
        }

        private void LimpiarFormulario()
        {
            IdEntry.Text = string.Empty;
            VehiculoIdEntry.Text = string.Empty;
            FechaEntry.Text = string.Empty;
            TipoServicioEntry.Text = string.Empty;
            CostoEntry.Text = string.Empty;
            TallerEntry.Text = string.Empty;
        }

        private Mantenimiento ConstruirMantenimientoDesdeFormulario(bool incluirId)
        {
            if (!int.TryParse(VehiculoIdEntry.Text, out int vehiculoId) || vehiculoId <= 0)
            {
                throw new ArgumentException("El Id del vehículo es obligatorio y debe ser mayor a 0.");
            }

            if (string.IsNullOrWhiteSpace(TipoServicioEntry.Text))
            {
                throw new ArgumentException("El tipo de servicio es obligatorio.");
            }

            return new Mantenimiento
            {
                Id = incluirId ? Convert.ToInt32(IdEntry.Text) : 0,
                VehiculoId = vehiculoId,
                Fecha = string.IsNullOrWhiteSpace(FechaEntry.Text)
                    ? DateTime.Today.ToString("yyyy-MM-dd")
                    : FechaEntry.Text.Trim(),
                TipoServicio = TipoServicioEntry.Text.Trim(),
                Costo = string.IsNullOrWhiteSpace(CostoEntry.Text) ? 0 : Convert.ToDouble(CostoEntry.Text),
                Taller = TallerEntry.Text?.Trim() ?? string.Empty
            };
        }

        private void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                var nuevoMantenimiento = _mantenimientos.Insertar(ConstruirMantenimientoDesdeFormulario(incluirId: false));
                IdEntry.Text = nuevoMantenimiento.Id.ToString();
                DisplayAlertAsync("Éxito", "Mantenimiento creado con éxito", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al crear el mantenimiento. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id) || id <= 0)
                {
                    DisplayAlertAsync("Validación", "Ingrese un Id válido para buscar", "OK");
                    return;
                }

                Mantenimiento? mantenimiento = _mantenimientos.LeerPorId(id);
                if (mantenimiento != null)
                {
                    CargarFormulario(mantenimiento);
                }
                else
                {
                    DisplayAlertAsync("Información", "Mantenimiento no encontrado", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer el mantenimiento. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id) || id <= 0)
                {
                    DisplayAlertAsync("Validación", "Ingrese un Id válido para actualizar", "OK");
                    return;
                }

                bool actualizado = _mantenimientos.Actualizar(ConstruirMantenimientoDesdeFormulario(incluirId: true));

                if (actualizado)
                {
                    DisplayAlertAsync("Éxito", "Mantenimiento actualizado con éxito", "OK");
                }
                else
                {
                    DisplayAlertAsync("Información", "No se pudo actualizar el mantenimiento", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al actualizar el mantenimiento. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id) || id <= 0)
                {
                    DisplayAlertAsync("Validación", "Ingrese un Id válido para borrar", "OK");
                    return;
                }

                bool eliminado = _mantenimientos.Eliminar(id);
                if (eliminado)
                {
                    LimpiarFormulario();
                    DisplayAlertAsync("Éxito", "Mantenimiento eliminado con éxito", "OK");
                }
                else
                {
                    DisplayAlertAsync("Información", "No se pudo eliminar el mantenimiento", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al borrar el mantenimiento. " + ex.Message, "OK");
            }
        }

        private void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            Navigation.PopAsync();
        }
    }
}
