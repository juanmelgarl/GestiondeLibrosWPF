using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Text;
using WpfApp4.Domain;
using WpfApp4.Infrastructure;
using WpfApp4.Repository;

namespace WpfApp4.Service
{
    public class Libroservice : Ilibrosrepository
    {
        private readonly DbContextOptions<Appdbcontext> _options;
        public Libroservice(DbContextOptions<Appdbcontext> options)
        {
            _options = options;
        }
        public void Agregarlibro(Libros libros)
        {
            using var db = new Appdbcontext(_options);
            db.Libros.Add(libros);
            db.SaveChanges();
        }
        public void Editar(Libros libros)
        {
            using var db = new Appdbcontext(_options);
            var libroexistente = db.Libros.FirstOrDefault(l => l.Id == libros.Id);
            if (libroexistente != null)
            {
                libroexistente.Nombrelibro = libros.Nombrelibro;
                libroexistente.Autor = libros.Autor;
                libroexistente.Descripcion = libros.Descripcion;
                libroexistente.Estado = libros.Estado;
                libroexistente.Genero = libros.Genero;
                libroexistente.Fechapublicacion = libros.Fechapublicacion;

            }
        }
        public List<Libros> Ordenar()
        {
            using var db  = new Appdbcontext( _options);
            return db.Libros.OrderByDescending(x => x.Id).ToList();
        }
        public void Eliminar(int id)
        {
            using var db = new Appdbcontext(_options);
            var libro = db.Libros.FirstOrDefault(x => x.Id == id);
            if (libro != null)
            {
                db.Libros.Remove(libro);
                db.SaveChanges();
            }

        }
        public void Actualizar(Libros libros)
        {
            using var db = new Appdbcontext(_options);
            db.Libros.Update(libros);
            db.SaveChanges ();
        }
        public List<Libros> GetAll()
        {
            using var db = new Appdbcontext(_options);
           return db.Libros.ToList();
        }
    }
}