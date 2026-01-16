using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class BibliotecaRepositorio : IBiblioteca
    {
        private readonly AppDbContext _appDbContext;
        public BibliotecaRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task CrearBiblioteca(Biblioteca biblioteca)
        {
            _appDbContext.bibliotecas.Add(biblioteca);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task EditarBiblioteca(Biblioteca biblioteca)
        {
            _appDbContext.bibliotecas.Update(biblioteca);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task EliminarBiblioteca(Guid id)
        {
            var biblioteca = await _appDbContext.bibliotecas.FindAsync(id);
            if (biblioteca != null)
            {
                _appDbContext.bibliotecas.Remove(biblioteca);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Biblioteca>> GetAll()
        {
            return await _appDbContext.bibliotecas.ToListAsync();
        }

        public async Task<Biblioteca> GetById(Guid id)
        {
            return await _appDbContext.bibliotecas.FindAsync(id);
        }
    }
}
