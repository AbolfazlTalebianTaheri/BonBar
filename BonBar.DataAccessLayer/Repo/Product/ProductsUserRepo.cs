using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.Entity.Migrations.Builders;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class ProductsUserRepo
    {
        UserDbContext dbContext;
        public ProductsUserRepo() => // Constractor
            dbContext = new UserDbContext();
        public bool AddProductForUser(ProductsUser productsUser, string phoneNumber, string whoIesale)
        {
            if (dbContext.ProductsForUsers.Any(x => x.PhoneNumber == phoneNumber && x.WhoIesale == whoIesale))
            {
                var productsForUser = dbContext.ProductsForUsers
                .First(x => x.PhoneNumber == phoneNumber && x.WhoIesale == whoIesale);
                productsForUser.ProductsUser.Add(productsUser);
                dbContext.SaveChanges();
                return true;
            }
            else
            {
                AddProductFirst(new ProductsForUser()
                {
                    PhoneNumber = phoneNumber,
                    WhoIesale = whoIesale,
                    CreationBy = productsUser.CreationBy,
                    ProductsUser = new List<ProductsUser>() { productsUser }
                });
                return false;
            }

        }
        private void AddProductFirst(ProductsForUser productsForUser)
        {
            dbContext.ProductsForUsers.Add(productsForUser);
            dbContext.SaveChanges();
        }
        //public bool UpdateProduct(ProductsForUser productsForUser)
        //{
        //    if (dbContext.ProductsForUsers.Any(x => x.Id == productsForUser.Id))
        //    {
        //        var products = dbContext.ProductsForUsers.Where(x => x.Id == productsForUser.Id).Single();
        //        products.ProductsUser.Name = productsForUser.ProductsUser.Name;
        //        products.ProductsUser.KG = productsForUser.ProductsUser.KG;
        //        products.ProductsUser.Quantity = productsForUser.ProductsUser.Quantity;
        //        products.ProductsUser.Salary = productsForUser.ProductsUser.Salary;
        //        products.ProductsUser.Fii = productsForUser.ProductsUser.Fii;
        //        products.ProductsUser.LastModificationTime = DateTime.Now;
        //        dbContext.SaveChanges();
        //        return true;
        //    }
        //    return false;
        //}
        public bool Delete(int userId, int productId)
        {
            if (dbContext.ProductsForUsers.Any(x => x.Id == userId))
            {
                var info = dbContext.ProductsForUsers.Where(x => x.Id == userId)
                    .SelectMany(x => x.ProductsUser)
                    .Where(x=>x.Id== productId)
                    .Single();
                //if(info ==null)
                //    return false;
                info.IsDeleted = true;
                dbContext.SaveChanges();
                return true;
                //dbContext.ProductsForUsers.Remove();
            }
            return false;
        }
        public List<ProductsUser> GetProductsUser(string phoneNumber, string whoIesale , string date = null)
        {
            if (date != null)
            {
                return dbContext.ProductsForUsers
                .Where(x => x.PhoneNumber == phoneNumber)
                .Where(x => x.WhoIesale == whoIesale)
                .SelectMany(x => x.ProductsUser)
                .Where(x=> x.CreationDate == date)
                .Where(x => !x.IsDeleted)
                .ToList();
            }
          return dbContext.ProductsForUsers
                .Where(x => x.PhoneNumber == phoneNumber)
                .Where(x => x.WhoIesale == whoIesale)
                .SelectMany(x => x.ProductsUser)
                .Where(x => !x.IsDeleted)
                .ToList();
        }
        public bool Update(ProductsUser productsUser, int idProduct, int idUser)
        {
            if (dbContext.ProductsForUsers.Any(x => x.Id == idUser))
            {
                var products = dbContext.ProductsForUsers.SelectMany(x => x.ProductsUser);
                var product = products.SingleOrDefault(x=>x.Id == idProduct);
                if(product == null)
                    return false;
                product.Name = productsUser.Name;
                //product.Fare = productsUser.Fare;
                product.KG= productsUser.KG;
                product.Fii= productsUser.Fii;
                product.ProductId = productsUser.ProductId;
                product.Quantity = productsUser.Quantity;
                product.LastModificationTime = DateTime.Now;
                dbContext.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
