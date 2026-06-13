using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class WhoIesaleRepo
    {
        WhoIesaleDbContext dbContext;
        public WhoIesaleRepo() => // Constractor
            dbContext = new WhoIesaleDbContext();
        public async Task<List<WhoIesale>> GetWhoIesalesAsync() => 
            await dbContext.WhoIesales
                .Where(x=>!x.IsDeleted)
                .ToListAsync();
    }
}
