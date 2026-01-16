using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;
using Infraestructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class AutorRepositorio:IAutor
    {
        private readonly AppDbContext _appDbContext;
        public AutorRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public Task Actualizar(Autor autor)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Autor>>All()
        {
            return await _appDbContext.autor.ToListAsync(); 
        }

        public async Task Crear(Autor autor)
        {
            _appDbContext.autor.Add(autor);
            await _appDbContext.SaveChangesAsync();
        }

        public Task<Autor> ObtenerId(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
