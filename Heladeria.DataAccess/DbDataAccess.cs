using Heladeria.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.DataAccess
{
    public class DbDataAccess : IdentityDbContext
    {
        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<Pedido> Pedidos { get; set; }
        public virtual DbSet<DetallePedido> DetallePedidos { get; set; }
        public virtual DbSet<GustoHelado> GustosHelados { get; set; }
        public virtual DbSet<MetodoPago> MetodosPago { get; set; }
        public virtual DbSet<PostreHelado> PostresHelados { get; set; }
        public virtual DbSet<Promocion> Promociones { get; set; }
        public virtual DbSet<Envase> Envases { get; set; }
        public virtual DbSet<Topping> Toppings { get; set; }
        public virtual DbSet<EnvaseTopping> EnvasesToppings { get; set; }
        public DbDataAccess(DbContextOptions<DbDataAccess> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
            
    }
}
