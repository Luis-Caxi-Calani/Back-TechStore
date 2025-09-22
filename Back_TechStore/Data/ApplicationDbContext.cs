using Back_TechStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Back_TechStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }

}
