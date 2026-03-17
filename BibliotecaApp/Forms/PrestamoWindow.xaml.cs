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

    public partial class PrestamoWindow : Window
    {
        BibliotecaService servicio = BibliotecaService.Instancia;
        int idPrestamo = 1;

        public PrestamoWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            cmbLibros.DisplayMemberPath = "Titulo";
            cmbUsuarios.DisplayMemberPath = "Nombre";
            cmbLibros.ItemsSource = servicio.Libros.Where(l => l.Disponible).ToList();
            cmbUsuarios.ItemsSource = servicio.Usuarios;

            tablaPrestamos.ItemsSource = servicio.Prestamos;
        }

        private void RegistrarPrestamo(object sender, RoutedEventArgs e)
        {
            if (cmbLibros.SelectedItem == null || cmbUsuarios.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un libro y un usuario");
                return;
            }

            Libro libro = (Libro)cmbLibros.SelectedItem;
            Usuario usuario = (Usuario)cmbUsuarios.SelectedItem;

            if (!libro.Disponible)
            {
                MessageBox.Show("Este libro ya está prestado");
                return;
            }

            Prestamo prestamo = new Prestamo
                        {
                Id = idPrestamo++,
                Material = libro,
                Usuario = usuario,
                FechaPrestamo = DateTime.Now,
                FechaEntrega = DateTime.Now.AddDays(10),
                Devuelto = false
            };

            servicio.Prestamos.Add(prestamo);

            libro.Disponible = false;

            tablaPrestamos.ItemsSource = null;
            tablaPrestamos.ItemsSource = servicio.Prestamos;

            cmbLibros.ItemsSource = servicio.Libros.Where(l => l.Disponible).ToList();
        }

        private void DevolucionLibro(object sender, RoutedEventArgs e)
        {
            if (tablaPrestamos.SelectedItem is Prestamo prestamo)
            {
                prestamo.Devuelto = true;
                prestamo.Material.Disponible = true;

                tablaPrestamos.ItemsSource = null;
                tablaPrestamos.ItemsSource = servicio.Prestamos;

                cmbLibros.ItemsSource = servicio.Libros.Where(l => l.Disponible).ToList();
            }
        }

        
    }
}
