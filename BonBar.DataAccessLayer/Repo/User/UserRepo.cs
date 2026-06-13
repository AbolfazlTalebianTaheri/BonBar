using BonBar.Domain;
using BonBar.Service;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class UserRepo : IDbResult
    {
        UserDbContext dbContext;
        public UserRepo() => // Constractor
            dbContext = new UserDbContext();
        public void Add(User user)
        {
            dbContext.Users.Add(user);
            dbContext.SaveChanges();
        }
        public void Delete(int id)
        {
            if (id < 0)
                return;
            var user = dbContext.Users.Single(x => x.Id == id);
            user.IsDeleted = true;
            user.DeletedTime = DateTime.Now;
            user.LastModificationTime = DateTime.Now;
            dbContext.SaveChanges();
        }
        public List<User> GetUser(string whoBarFroshi, int id) =>
            dbContext.Users
                .Where(x => x.IsDeleted == false)
                .Where(x => x.WhoIesale == whoBarFroshi)
                .Where(x => x.Id == id)
                .ToList();
        public List<User> GetUsers(string whoBarFroshi) =>
            dbContext.Users
                .Where(x => x.IsDeleted == false)
                .Where(x => x.WhoIesale == whoBarFroshi)
                .ToList();
        public List<User> GetUsersForSerche(string whoIesale, string userNameOrPhoneNumber) => dbContext.Users
                .Where(x => x.IsDeleted == false)
                .Where(x => x.WhoIesale == whoIesale)
                .Where(x => x.UserName.Contains(userNameOrPhoneNumber)
                || x.PhoneNumber.Contains(userNameOrPhoneNumber))
                .ToList();

        public void Update(User user)
        {
            if (!dbContext.Users.Any(x => x.Id == user.Id))
                return;
            var person = dbContext.Users.Single(x => x.Id == user.Id);
            person.UserName = user.UserName;
            person.LastModificationTime = DateTime.Now;
            person.PhoneNumber = user.PhoneNumber;
            dbContext.SaveChanges();
        }
        public bool DuplicateUser(string phoneNumber, string whoIesale) =>
           dbContext.Users.Any(x => x.PhoneNumber == phoneNumber && x.WhoIesale == whoIesale);
    }
}
