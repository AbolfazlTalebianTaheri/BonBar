using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class AdminRepo
    {
        WhoIesaleDbContext dbContext;
        public AdminRepo() => dbContext = new WhoIesaleDbContext(); // Constractor
        public async Task<bool> IsValidLoginAdminAsync(string whoIesale, string phoneNumber) =>
            await dbContext.Admins
                .AnyAsync(x => x.NameWhoIesale == whoIesale && x.PhoneNumber == phoneNumber);
    }
}
