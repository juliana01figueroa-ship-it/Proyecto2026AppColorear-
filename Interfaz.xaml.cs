using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Proyecto2026AppColorear
{

    using System.Windows;

    public partial class InterfazPlantilla : Window
    {

        public InterfazPlantilla()
        {

            InitializeComponent();
        }

        private void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            var Ventana = new InterfazPlantilla();
            Ventana.Show();
            this.Close(); // Cierra la ventana principal
        }


        private void BtnAjustes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Configuración de la aplicación");
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();// instruccion de wpf, cierra completamente la aplicacion 
        }


    }



}