using BonBar.Domain;
using BonBar.Service;
using System.Collections.Generic;

namespace BonBar.DataAccessLayer
{
    public interface IDbResult
    {
        void Add(User user);
        void Update(User user);
        void Delete(int id);
        List<User> GetUsers(string whoBarFroshi);
    }
}