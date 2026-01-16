using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class LibroDTOs
    {
        public string Titulo { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public Guid IdAutor { get; set; } /*Clave foranea para relacionar con Autor*/
        public Autor? Autor { get; set; } /*Propiedad de navegacion para relacionar con Autor*/

    }
}
