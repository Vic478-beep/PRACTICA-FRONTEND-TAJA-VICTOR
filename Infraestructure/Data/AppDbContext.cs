using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Domain.Entities;

namespace Infraestructure.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Autor> autor { get; set; }
        public DbSet<Libro> libros { get; set; }
        public DbSet<Biblioteca> bibliotecas { get; set; }
    }
}
