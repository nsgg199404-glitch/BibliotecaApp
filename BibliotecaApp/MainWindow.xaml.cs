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
using BibliotecaApp.Forms;

namespace BibliotecaApp
{
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
               

        private void AbrirLibros(object sender, RoutedEventArgs e)
        {
            LibrosWindow ventana = new LibrosWindow();
            ventana.Show();


        }

        private void AbrirUsuario(object sender, RoutedEventArgs e)
        {

            UsuariosWindow ventana = new UsuariosWindow();
                ventana.Show();
        }

        private void AbrirPrestamos(object sender, RoutedEventArgs e)
        {

            PrestamoWindow ventana = new PrestamoWindow();
            ventana.Show();
        }

      


        private void AbrirEstadisticas(object sender, RoutedEventArgs e)
        {
            EstadisticasWindow ventana = new EstadisticasWindow();
            ventana.Show();
        }

    }
}