using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class ProductRepo
    {
        UserDbContext dbContext;
        public ProductRepo()
        {
            dbContext = new UserDbContext();
        }
        public int GetIndexProduct(string productName)
        {
            // ProductsUsers باید ریلیشن زد برای محصولات کاربر
            var product = dbContext.Products.Where(x => x.Name == productName).Single(); // Faill
            return product.Id;
        }
    }
}
