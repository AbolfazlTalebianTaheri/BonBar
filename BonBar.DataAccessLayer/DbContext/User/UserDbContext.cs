using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class UserDbContext : DbContext
    {
        public UserDbContext() : base("Data Source=.;Initial Catalog=BonBar;Integrated Security=True;Encrypt=False")
        { }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductsUser> ProductsUsers { get; set; }
        public DbSet<ProductsForUser> ProductsForUsers{ get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
            .HasKey(property => property.Id);
            modelBuilder.Entity<User>()
            .HasKey(property => property.Id);
            modelBuilder.Entity<User>()
                .Property(x => x.PhoneNumber)
                .IsRequired();
            modelBuilder.Entity<ProductsForUser>()
            .HasKey(property => property.Id);
            modelBuilder.Entity<Product>()
                .Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();
            modelBuilder.Entity<Product>()
                .Property(x => x.WhoIesale)
                .HasMaxLength(80)
                .IsRequired();
            modelBuilder.Entity<ProductsForUser>()
            .Property(x => x.WhoIesale)
            .HasMaxLength(80)
            .IsRequired();
            modelBuilder.Entity<ProductsForUser>()
            .Property(x => x.PhoneNumber)
            .HasMaxLength(11)
            .IsRequired();
            modelBuilder.Entity<ProductsUser>()
            .Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();
            modelBuilder.Entity<ProductsUser>()
            .Property(x => x.Fare)
            .IsRequired();
            modelBuilder.Entity<ProductsUser>()
            .Property(x => x.CreationDate)
            .HasMaxLength(10)
            .IsRequired();
            modelBuilder.Entity<User>()
            .Property(x => x.UserName)
            .HasMaxLength(50)
            .IsRequired();
            modelBuilder.Entity<User>()
            .Property(x => x.PhoneNumber)
            .HasMaxLength(11)
            .IsRequired();
            modelBuilder.Entity<User>()
            .Property(x => x.WhoIesale)
            .HasMaxLength(80)
            .IsRequired();
        }
    }
}
