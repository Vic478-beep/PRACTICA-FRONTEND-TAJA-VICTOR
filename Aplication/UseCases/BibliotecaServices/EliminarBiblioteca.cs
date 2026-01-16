using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;

namespace Aplication.UseCases.BibliotecaServices
{
    public class EliminarBiblioteca
    {
        private readonly IBiblioteca _biblioteca;
        public EliminarBiblioteca(IBiblioteca biblioteca)
        {
            _biblioteca = biblioteca;
        }
        public async Task<string> EjecutarAsync(Guid id)
        {
            await _biblioteca.EliminarBiblioteca(id);
            return "La biblioteca ha sido eliminada correctamente.";
        }
    }
}
