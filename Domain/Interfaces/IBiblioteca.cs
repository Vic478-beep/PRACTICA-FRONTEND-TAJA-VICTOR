using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IBiblioteca
    {
        //Reglas De Negocio
        Task<IEnumerable<Biblioteca>>GetAll();
        Task<Biblioteca> GetById(Guid id);
        Task CrearBiblioteca(Biblioteca biblioteca);
        Task EditarBiblioteca(Biblioteca biblioteca);
        Task EliminarBiblioteca(Guid id);
    }
}
