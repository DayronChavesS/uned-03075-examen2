using Microsoft.EntityFrameworkCore;
using PIZZAGRILL_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIZZAGRILL_API.Database
{
    public class ContextoDB : DbContext
    {
        public ContextoDB(DbContextOptions<ContextoDB> opciones) : base(opciones)
        {
        }

        public DbSet<Models.Producto> Producto { get; set; }

        public DbSet<Models.Venta> Venta { get; set; }

        /*
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>()
                .HasOne(a => a.Venta)
                .WithOne(b => b.Producto)
                .HasForeignKey<Producto>(b => b.ID);
        }
        */
    }
}
