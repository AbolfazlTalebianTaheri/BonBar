using BonBar.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class ProductService
    {
        ProductRepo productRepo;
        public ProductService()
        {
            productRepo =new ProductRepo();
        }
        public int GetIndexProduct(string productName)
        {
            return productRepo.GetIndexProduct(productName);
        }
    }
}
