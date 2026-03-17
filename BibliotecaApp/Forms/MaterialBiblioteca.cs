using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaApp.Models
{
    public class MaterialBiblioteca
    {

        public int Id { get; set;  }
        public string Titulo { get; set; } = "";
        public bool Disponible { get; set; } = true;
        public virtual int DiasPrestados()
        {
            return 7;

        }
    }
}
