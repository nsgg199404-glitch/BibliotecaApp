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
    public partial class LibrosWindow : Window
    {
        BibliotecaService servicio = BibliotecaService.Instancia;
        int idLibro = 1;


        public LibrosWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            tablaLibros.ItemsSource = servicio.Libros;
        }
        private void AgregarLibro(object sender, RoutedEventArgs e)
        {
            if (txtTitulo.Text == "" || txtAutor.Text == "" || txtAnio.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio))
            {
                MessageBox.Show("El año debe ser un número válido");
                return;
            }

            Libro libro = new Libro
            {
                
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text,
                Anio = anio,
                Disponible = true
            };

            servicio.AgregarLibro(libro);

            tablaLibros.ItemsSource = null;
            tablaLibros.ItemsSource = servicio.Libros;

            txtTitulo.Clear();
            txtAutor.Clear();
            txtAnio.Clear();
            
        }

        private void EliminarLibro(object sender, RoutedEventArgs e)
        {
            if (tablaLibros.SelectedItem is Libro libroSeleccionado)
            {
                servicio.EliminarLibro(libroSeleccionado.Id);

                tablaLibros.ItemsSource = null;
                tablaLibros.ItemsSource = servicio.Libros;
            }
        }

        private void EditarLibro(object sender, RoutedEventArgs e)
        {
            if (tablaLibros.SelectedItem is Libro libroSeleccionado)
            {
                libroSeleccionado.Titulo = txtTitulo.Text;
                libroSeleccionado.Autor = txtAutor.Text;
                libroSeleccionado.Anio = int.Parse(txtAnio.Text);


                tablaLibros.ItemsSource = null;
                tablaLibros.ItemsSource = servicio.Libros;
            }
        }

        private void txtAutor_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtAnio_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void txtID_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void tablaLibros_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tablaLibros.SelectedItem is Libro libroSeleccionado)
            {
                txtTitulo.Text = libroSeleccionado.Titulo;
                txtAutor.Text = libroSeleccionado.Autor;                
                txtAnio.Text = libroSeleccionado.Anio.ToString();
            }
        }


    }
}
