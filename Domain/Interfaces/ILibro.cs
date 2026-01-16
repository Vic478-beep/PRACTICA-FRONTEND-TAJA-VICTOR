using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ILibro
    {
        /* REGLAS DE NEGOCIO */
        Task<IEnumerable<Libro>>All();
        Task<Libro> ObtenerId(Guid id);
        Task Crear(Libro libro);
        Task Actualizar(Libro libro);

    }
}
