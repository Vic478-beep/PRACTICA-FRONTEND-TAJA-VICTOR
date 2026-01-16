using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearAutor
    {
        //El caso de uso con las reglas de negocio, entonces tengo que invocar a las entidades
        private readonly IAutor _autor;
        public CrearAutor(IAutor autor)
        {
            _autor = autor;
        }
        public async Task EjecutarAsync(Autor autor)
        {
            //Aqui haremos validaciones
            ValidarAutor(autor);
            await _autor.Crear(autor);
        }
        private void ValidarAutor(Autor autor)
        {
            if (string.IsNullOrWhiteSpace(autor.Nombre))
            {
                throw new ArgumentException("El nombre del autor no puede estar vacio.");
            }
            if (string.IsNullOrWhiteSpace(autor.Apellido))
            {
                throw new ArgumentException("El apellido del autor no puede estar vacio.");
            }
            if (string.IsNullOrWhiteSpace(autor.Nacionalidad))
            {
                throw new ArgumentException("La nacionalidad del autor no puede estar vacio.");
            }
        }
    }
}
