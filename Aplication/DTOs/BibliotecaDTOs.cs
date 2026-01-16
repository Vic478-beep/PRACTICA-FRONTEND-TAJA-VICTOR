using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class BibliotecaDTOs
    {
        public Guid id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Guid IdLibro { get; set; }
        public Libro? Libro { get; set; }
    }
}
