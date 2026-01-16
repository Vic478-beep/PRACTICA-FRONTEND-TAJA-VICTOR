using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IAutor
    {
        /*REGLAS DE NEGOCIO*/
        Task<IEnumerable<Autor>>All();
        Task<Autor>ObtenerId(Guid id);
        Task Crear(Autor autor);
        Task Actualizar(Autor autor);
    }
}
