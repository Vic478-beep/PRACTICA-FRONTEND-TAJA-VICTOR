using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Autor
    {
        public Guid Id { get; set; } /*Guid Me permite autogenerar IDs*/
        public string Nombre { get; set; } = string.Empty; /*Le digo que si la cadena no tiene ningun valor le ponemos empty para evitar errores por estar en null*/
        public string Apellido { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = string.Empty;
        public ICollection<Autor>? Autores { get; set; } = new List<Autor>();/*Propiedad de navegacion para relacionar con Libro*/
    }
}
