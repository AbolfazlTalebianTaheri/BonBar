using BonBar.Service;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class CheckLoginUserRepo
    {
        UserDbContext dbContext;
        public CheckLoginUserRepo() => dbContext = new UserDbContext(); // Constractor
        public async Task<OperationResult<int>> IsLoginUser(string phoneNumber, string whoIesale)
        {
            int userId = await dbContext.Users
                   .Where(x => x.PhoneNumber == phoneNumber)
                   .Where(x => x.WhoIesale == whoIesale)
                   .Select(x => x.Id)
                   .SingleOrDefaultAsync();
            if (userId != 0)
                return OperationResult<int>.Success<int>(Mesages.FoundUser, userId);
            return OperationResult<int>.Failed(Mesages.NotFoundUser);
        }
    }
}
