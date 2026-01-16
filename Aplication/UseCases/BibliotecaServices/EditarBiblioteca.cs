using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases.BibliotecaServices
{
    public class EditarBiblioteca
    {
        private readonly IBiblioteca _biblioteca;
        public EditarBiblioteca(IBiblioteca biblioteca)
        {
            _biblioteca = biblioteca;
        }
        public async Task EjecutarAsync(Biblioteca biblioteca)
        {
            ValidarBiblioteca(biblioteca);
            await _biblioteca.EditarBiblioteca(biblioteca);
        }
        private void ValidarBiblioteca(Biblioteca biblioteca)
        {
            if (biblioteca is null)
                throw new ArgumentNullException(nameof(biblioteca), "La biblioteca no puede ser nula.");
            if (string.IsNullOrWhiteSpace(biblioteca.Nombre))
                throw new ArgumentException("El nombre de la biblioteca no puede estar vacio.");
            if (string.IsNullOrEmpty(biblioteca.Ubicacion))
                throw new ArgumentException("La ubicacion de la biblioteca no puede estar vacia.");
        }
    }
}
