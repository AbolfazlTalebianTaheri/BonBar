using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class WhoIesaleDbContext : DbContext
    {
        public WhoIesaleDbContext() : base("Data Source=.;Initial Catalog=ManegeWhoIesale;Integrated Security=True;Encrypt=False")
        { }
        public DbSet<WhoIesale> WhoIesales { get; set; }
        public DbSet<Admin> Admins { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>()
                .Property(x => x.PhoneNumber)
                .HasMaxLength(11)
                .IsFixedLength();
        }
    }
}
