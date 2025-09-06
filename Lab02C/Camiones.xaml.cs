using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab02C
{
    /// <summary>
    /// Lógica de interacción para Camiones.xaml
    /// </summary>
    public partial class Camiones : Window
    {
        public class Camion
        {
            public int Id { get; set; }
            public string Placa { get; set; }
            public double PesoMaximo { get; set; }
            public double PesoVacio { get; set; }
            public string Estado { get; set; }
        }

        private ObservableCollection<Camion> _camiones;

        private bool _editando = false;
        private int _idEdicion = -1;

        public Camiones()
        {
            InitializeComponent();

            // Inicializar la colección de camiones
            _camiones = new ObservableCollection<Camion>();

            // Agregar algunos datos de ejemplo
            _camiones.Add(new Camion { Id = 1, Placa = "ABC-123", PesoMaximo = 5000, PesoVacio = 1200, Estado = "Activo" });
            _camiones.Add(new Camion { Id = 2, Placa = "DEF-456", PesoMaximo = 8000, PesoVacio = 2500, Estado = "Activo" });
            _camiones.Add(new Camion { Id = 3, Placa = "GHI-789", PesoMaximo = 12000, PesoVacio = 3800, Estado = "Inactivo" });

            // Asignar la colección como origen de datos del DataGrid
            dgCamiones.ItemsSource = _camiones;

            dgCamiones.LoadingRow += (s, e) => {
                // Obtener botones de editar y eliminar de la fila
                DataGridRow row = e.Row;
                StackPanel panel = dgCamiones.Columns[5].GetCellContent(row) as StackPanel;
                if (panel != null)
                {
                    Button btnEditar = panel.Children[0] as Button;
                    Button btnEliminar = panel.Children[1] as Button;

                    if (btnEditar != null && btnEliminar != null)
                    {
                        btnEditar.Click += (sender, evt) => {
                            Camion camion = ((Button)sender).DataContext as Camion;
                            if (camion != null)
                                EditarCamion(camion);
                        };

                        btnEliminar.Click += (sender, evt) => {
                            Camion camion = ((Button)sender).DataContext as Camion;
                            if (camion != null)
                                EliminarCamion(camion);
                        };
                    }
                }
            };
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPesoMaximo.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtPesoVacio.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Error de validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validar que los pesos sean números válidos
            double pesoMaximo, pesoVacio;

            if (!double.TryParse(txtPesoMaximo.Text, out pesoMaximo) ||
                !double.TryParse(txtPesoVacio.Text, out pesoVacio))
            {
                MessageBox.Show("Los campos de peso deben ser números válidos", "Error de validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editando)
            {
                // Encontrar el camión que estamos editando
                var camionEditar = _camiones.FirstOrDefault(c => c.Id == _idEdicion);
                if (camionEditar != null)
                {
                    camionEditar.Placa = txtPlaca.Text;
                    camionEditar.PesoMaximo = pesoMaximo;
                    camionEditar.PesoVacio = pesoVacio;

                    MessageBox.Show("Camión actualizado correctamente", "Éxito",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Salir del modo edición
                _editando = false;
                _idEdicion = -1;
            }
            else
            {
                // Crear un nuevo camión
                int nuevoId = _camiones.Count > 0 ? _camiones.Max(c => c.Id) + 1 : 1;

                Camion nuevoCamion = new Camion
                {
                    Id = nuevoId,
                    Placa = txtPlaca.Text,
                    PesoMaximo = pesoMaximo,
                    PesoVacio = pesoVacio,
                    Estado = "Activo"
                };

                // Agregar a la colección
                _camiones.Add(nuevoCamion);

                MessageBox.Show("Camión registrado correctamente", "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Refrescar el DataGrid (aunque no es necesario con ObservableCollection)
            dgCamiones.Items.Refresh();

            // Limpiar el formulario para un nuevo registro
            LimpiarFormulario();
        }

        private void EditarCamion(Camion camion)
        {
            // Cargar datos del camión en el formulario
            txtPlaca.Text = camion.Placa;
            txtPesoMaximo.Text = camion.PesoMaximo.ToString();
            txtPesoVacio.Text = camion.PesoVacio.ToString();

            // Activar modo edición
            _editando = true;
            _idEdicion = camion.Id;
        }

        private void EliminarCamion(Camion camion)
        {
            // Confirmar eliminación
            MessageBoxResult result = MessageBox.Show(
                $"¿Está seguro que desea eliminar el camión con placa {camion.Placa}?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Remover el camión de la colección
                _camiones.Remove(camion);

                MessageBox.Show("Camión eliminado correctamente", "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LimpiarFormulario()
        {
            txtPlaca.Clear();
            txtPesoMaximo.Clear();
            txtPesoVacio.Clear();

            // Desactivar modo edición
            _editando = false;
            _idEdicion = -1;

            // Enfocar primer campo
            txtPesoMaximo.Focus();
        }
    }
}
