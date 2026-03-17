using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaApp.Models;



namespace BibliotecaApp.Services { 


    public class BibliotecaService
{

    public static BibliotecaService Instancia = new BibliotecaService();

    /* LISTAS */

    public List<Libro> Libros { get; set; } = new List<Libro>()
        {
            new Libro{ Id=1, Titulo="Don Quijote", Autor="Cervantes", Anio=1605, Disponible=true },
            new Libro{ Id=2, Titulo="El Principito", Autor="Antoine", Anio=1943, Disponible=true },
            new Libro{ Id=3, Titulo="Cien años de soledad", Autor="Gabriel García Márquez", Anio=1967, Disponible=true },
            new Libro{ Id=4, Titulo="Jicaras Tristes", Autor="Alfredo Espino", Anio=1936, Disponible=true },
            new Libro{ Id=5, Titulo="La Odisea e Ilíada", Autor="Homero", Anio=750, Disponible=true },
            new Libro{ Id=6, Titulo="Las mil y una noches", Autor="Varios autores", Anio=850, Disponible=true }
        };

    public List<Usuario> Usuarios { get; set; } = new List<Usuario>()
        {
            new Usuario{ Id=1, Nombre="Carlos Garcia", Email="carlos@email.com" },
            new Usuario{ Id=2, Nombre="Maria Flores", Email="maria@email.com" },
            new Usuario{ Id=3, Nombre="Ana Hernandez", Email="ana@email.com" },
            new Usuario{ Id=4, Nombre="karla Martinez", Email="KarlaM@email.com" },
            new Usuario{ Id=5, Nombre="Efrain Ortiz", Email="Efra.Oz@emailcom"}
        };

    public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();


    /* CRUD LIBROS */

    public void AgregarLibro(Libro libro) =>

        Libros.Add(libro);


    public List<Libro> ObtenerLibros()
    {
        return Libros;
    }

    public void ActualizarLibro(int id, Libro libroActualizado)
    {
        var libro = Libros.Find(l => l.Id == id);

        if (libro != null)
        {
            libro.Titulo = libroActualizado.Titulo;
            libro.Autor = libroActualizado.Autor;
            libro.Anio = libroActualizado.Anio;
        }
    }

    public void EliminarLibro(int id)
    {
        Libros.RemoveAll(l => l.Id == id);
    }


    /* CRUD USUARIOS */

    public void AgregarUsuarios(Usuario usuario) =>

        Usuarios.Add(usuario);


    public void EliminarUsuario(int id)

    {
        var usuario = Usuarios.FirstOrDefault(u => u.Id == id);

        {
            Usuarios.RemoveAll(u => u.Id == id);
        }
    }
}
    }