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
using BibliotecaApp.Models;
using BibliotecaApp.Services;


namespace BibliotecaApp.Forms
{
    
    public partial class UsuariosWindow : Window
    {
        BibliotecaService servicio = BibliotecaService.Instancia;
        int idUsuario = 1;

        public UsuariosWindow()
        {
            InitializeComponent();
            idUsuario = servicio.Usuarios.Any() ? servicio.Usuarios.Max(u => u.Id) + 1 : 1;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            tablaUsuarios.ItemsSource = null;
            tablaUsuarios.ItemsSource = servicio.Usuarios;
        }

        private void AgregarUsuario(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return;
            }

            Usuario usuario = new Usuario
            {
                Id = idUsuario++,
                Nombre = txtNombre.Text,
                Email = txtEmail.Text,
            };

            servicio.AgregarUsuarios(usuario);

            tablaUsuarios.ItemsSource = null;
            tablaUsuarios.ItemsSource = servicio.Usuarios;

            txtNombre.Clear();
            txtEmail.Clear();
        }

        private void EliminarUsuario(object sender, RoutedEventArgs e)
        {
            if (tablaUsuarios.SelectedItem is Usuario usuarioSeleccionado)
            {
                servicio.EliminarUsuario(usuarioSeleccionado.Id);

                tablaUsuarios.ItemsSource = null;
                tablaUsuarios.ItemsSource = servicio.Usuarios;
            }
        }        
        
        private void tablaUsuarios_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tablaUsuarios.SelectedItem is Usuario u)
            {
                txtNombre.Text = u.Nombre;
                txtEmail.Text = u.Email;
            }
        }
    }
}
