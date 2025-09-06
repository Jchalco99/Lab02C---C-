using System;
using System.Collections.Generic;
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
    /// Lógica de interacción para Salidas.xaml
    /// </summary>
    public partial class Salidas : Window
    {
        public Salidas()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("¿Está seguro que desea cancelar el registro?",
                "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumeroDocumento.Text) ||
                string.IsNullOrWhiteSpace(txtPeso.Text) ||
                cmbTipoDocumento.SelectedItem == null ||
                cmbTipoAuto.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtNombreTransportista.Text) ||
                dtpFechaHora.SelectedDate == null ||
                string.IsNullOrWhiteSpace(txtPesoIngreso.Text) ||
                string.IsNullOrWhiteSpace(txtPesoSalida.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Error de validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double peso, pesoIngreso, pesoSalida;

            if (!double.TryParse(txtPeso.Text, out peso) ||
                !double.TryParse(txtPesoIngreso.Text, out pesoIngreso) ||
                !double.TryParse(txtPesoSalida.Text, out pesoSalida))
            {
                MessageBox.Show("Los campos de peso deben ser números válidos", "Error de validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Registro de salida guardado correctamente", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);

            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNumeroDocumento.Clear();
            txtPeso.Clear();
            cmbTipoDocumento.SelectedIndex = -1;
            cmbTipoAuto.SelectedIndex = -1;
            txtNombreTransportista.Clear();
            dtpFechaHora.SelectedDate = DateTime.Now;
            txtPesoIngreso.Clear();
            txtPesoSalida.Clear();
        }
    }
}
