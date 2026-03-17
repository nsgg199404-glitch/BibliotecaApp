using BibliotecaApp.Services;
using LiveCharts;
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
using LiveCharts.Wpf;


namespace BibliotecaApp.Forms
{
    public partial class EstadisticasWindow : Window
    {
        BibliotecaService servicio = BibliotecaService.Instancia;

        public EstadisticasWindow()
        {
            InitializeComponent();
            CargarGraficos();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CargarGraficos();
        }

        private void CargarGraficos()
        {
            // ===== GRÁFICO DE LIBROS =====
            int disponibles = servicio.Libros.Count(l => l.Disponible);
            int prestados = servicio.Libros.Count(l => !l.Disponible);

            graficoLibros.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Cantidad",
                    Values = new ChartValues<int> { disponibles, prestados }
                }
            };

            graficoLibros.AxisX.Clear();
            graficoLibros.AxisX.Add(new Axis
            {
                Labels = new[] { "L.Disponibles", "L.Prestados" }
            });

            // ===== GRÁFICO DE PRÉSTAMOS =====
            int activos = servicio.Prestamos.Count(p => !p.Devuelto);
            

            
            graficoPrestamos.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Préstamos",
                    Values = new ChartValues<int> { activos }
                }
            };

            graficoPrestamos.AxisX.Clear();
            graficoPrestamos.AxisX.Add(new Axis
            {
                Labels = new[] { "Usuarios Activos" }
            });
        }
    }
}

