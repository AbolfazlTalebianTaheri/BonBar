using BonBar.Domain;
using BonBar.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.DataAccessLayer
{
    public class ManageProductsRepo
    {
        UserDbContext dbContext;
        public ManageProductsRepo() => dbContext = new UserDbContext();
        public void Add(Product product)
        {
            dbContext.Products.Add(product);
            dbContext.SaveChanges();
        }
        public void Update(Product productInfo)
        {
            if (!dbContext.Products.Any(x => x.Id == productInfo.Id))
                return;
            var product = dbContext.Products.Single(x => x.Id == productInfo.Id);
            product.Name = productInfo.Name;
            if (productInfo.Fare != -1)
                product.Fare = productInfo.Fare;
            product.LastModificationTime = DateTime.Now;
            dbContext.SaveChanges();
        }
        public bool Delete(int id)
        {
            if (id <= 0)
                return false;
            var product = dbContext.Products.Single(x => x.Id == id);
            product.IsDeleted = true;
            dbContext.SaveChanges();
            return true;
        }
        public List<Product> GetProducts(string whoIesale) =>
            dbContext.Products
            .Where(x => x.IsDeleted == false)
            .Where(x => x.WhoIesale == whoIesale)
            .ToList();
        public Product GetProduct(int id) =>
            dbContext.Products.Where(x => x.IsDeleted == false)
                .Single(x => x.Id == id);
        public int GetNumberProduct(string name)
        {
            var id = dbContext.Products.SingleOrDefault(x => x.Name == name).Id;
            if (id != null)
                return id;
            else return -1;
        }
        public bool IsThereProducts(string nameProduct, string whoIesale) =>
            dbContext.Products.Any(x => x.Name == nameProduct && x.WhoIesale == whoIesale);
    }
}
