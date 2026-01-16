using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UseCases
{
    public class CrearLibro
    {
        //El caso de uso con las reglas de negocio, entonces tengo que invocar a las entidades
        private readonly ILibro _libro;
        public CrearLibro(ILibro libro)
        {
            _libro = libro;
        }
        public async Task EjecutarAsync(Libro libro)
        {
            //Aqui haremos validaciones
            ValidarLibro(libro);
            await _libro.Crear(libro);
        }
        private void ValidarLibro(Libro libro)
        {
            if (libro is null)
            {
                throw new ArgumentException(nameof(libro), "El libro no puede.");
            }
            if (string.IsNullOrWhiteSpace(libro.Titulo))
            {
                throw new ArgumentException("Existe un error en el titulo");
            }
            if (libro.IdAutor == Guid.Empty)
            {
                throw new ArgumentException("Existe un error en el identificador del autor..");
            }
            //CONSISTENCIA ENTRE NAVEGACION Y FK (SI AUTOR VIENE SETEADO)
            if (libro.Autor is not null && libro.Autor.Id != libro.IdAutor)
            {
                throw new ArgumentException("El autor de navegacion no...");
            }
        }
    }
}
