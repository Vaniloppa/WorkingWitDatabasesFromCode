using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WorkingWitDatabasesFromCode.Models;

namespace WorkingWitDatabasesFromCode
{
    internal class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=MyDatabase")
        {
        }
        public DbSet<NPC> NPCs { get; set; }
        public DbSet<Farmer> Farmers { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NPC>().ToTable("NPC");
            modelBuilder.Entity<Farmer>().ToTable("Farmers");

            modelBuilder.Entity<NPC>().HasKey(n => n.name);
            modelBuilder.Entity<Farmer>().HasKey(f => f.farmerId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
