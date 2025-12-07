using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp4.Domain
{
    public class Libros
    {
        [Key]
        public int Id { get; set; }

        public string Nombrelibro { get; set; }
        public string Descripcion { get; set; }
        public string Genero { get; set; }
        public string Autor {  get; set; }
        public DateTime Fechapublicacion {  get; set; }
        public bool Estado { get; set; }
    }
}
