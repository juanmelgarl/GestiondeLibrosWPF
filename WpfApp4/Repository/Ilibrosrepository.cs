using System;
using System.Collections.Generic;
using System.Text;
using WpfApp4.Domain;

namespace WpfApp4.Repository
{
    public interface Ilibrosrepository
    {
        void Agregarlibro(Libros libros);
        void Actualizar(Libros libros) ;
        void Editar(Libros libros) ;
        void Eliminar(int id);
        List<Libros> GetAll();
        List<Libros> Ordenar();
    }
}
