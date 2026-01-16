using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class AutorDTOs
    {
        public string Nombre { get; set; } = string.Empty; /*Le digo que si la cadena no tiene ningun valor le ponemos empty para evitar errores por estar en null*/
        public string Apellido { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = string.Empty;
    }
}
