using BibliotecaApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp.Models
{
    public class Libro : MaterialBiblioteca
    {
        public string? Autor { get; set; }
        public int Anio { get; set; }

        public override int DiasPrestados()
        {
            return 15;
        }


        public override string ToString()
        {
            return Titulo + " - " + Autor;
        }
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public override string ToString()
        {
            return Nombre + " - " + Email;
        }
    }

    public class Prestamo
    {
        public int Id { get; set; }
        public MaterialBiblioteca Material { get; set; } = new Libro();
        public Usuario? Usuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaEntrega { get; set; } 
        public DateTime FechaDevolucion

        {
            get
            {
                return FechaPrestamo.AddDays(Material.DiasPrestados());
            }
        }
        public bool Devuelto { get; set; }
    }
}