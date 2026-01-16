using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Libro
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public Guid IdAutor { get; set; } /*Clave foranea para relacionar con Autor*/
        public Autor? Autor { get; set; } /*Propiedad de navegacion para relacionar con Autor*/
    }
}
