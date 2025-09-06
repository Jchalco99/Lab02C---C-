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
    /// Lógica de interacción para Home.xaml
    /// </summary>
    public partial class Home : Window
    {
        public Home()
        {
            InitializeComponent();
        }

        private void btnOperaciones_Click(object sender, RoutedEventArgs e)
        {
            Operaciones operaciones = new Operaciones();
            operaciones.Owner = this;
            this.Hide();
            operaciones.ShowDialog();
            this.Show();
        }

        private void btnMantenimientos_Click(object sender, RoutedEventArgs e)
        {
            Mantenimientos mantenimientos = new Mantenimientos();
            mantenimientos.Owner = this;
            this.Hide();
            mantenimientos.ShowDialog();
            this.Show();
        }
    }
}
