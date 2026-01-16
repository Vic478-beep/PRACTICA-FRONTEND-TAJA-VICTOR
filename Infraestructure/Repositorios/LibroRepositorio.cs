using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;

namespace Infraestructure.Repositorios
{
    public class LibroRepositorio : ILibro
    {
        private readonly AppDbContext _appDbContext;
        public LibroRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public Task Actualizar(Libro libro)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Libro>> All()
        {
            return await _appDbContext.libros.ToListAsync();
        }

        public async Task Crear(Libro libro)
        {
            _appDbContext.libros.Add(libro);
            await _appDbContext.SaveChangesAsync();
        }

        public Task<Libro> ObtenerId(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
