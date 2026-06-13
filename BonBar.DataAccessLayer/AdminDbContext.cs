using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class AdminDbContext : DbContext
    {
        public AdminDbContext() : base("Data Source=.;Initial Catalog=Admin;Integrated Security=True;Encrypt=False")
        {
            
        }
        public DbSet<Admin> Admins { get; set; }
    }
}
