using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class GetProductsUserRepo
    {
        UserDbContext dbContext;
        public GetProductsUserRepo() => dbContext = new UserDbContext(); // Constractor
        //public List<ProductsUser> GetProducts(string date) =>
        //    dbContext.ProductsUsers.Where(x=>x.CreationDate==date).ToList();
        public List<ProductsUser> GetProducts(InfoGetProducts infoGetProducts) => dbContext.ProductsForUsers
                .Where(x => x.PhoneNumber == infoGetProducts.PhoneNumber)
                .Where(x => x.WhoIesale == infoGetProducts.WhoIesale)
                .SelectMany(x => x.ProductsUser)
                .Where(x => x.CreationDate == infoGetProducts.Date)
                .ToList();
    }
}
