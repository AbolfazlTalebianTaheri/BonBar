using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Service.DTO;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class ManageProductsService
    {
        ManageProductsRepo manageProductsRepo;
        IsValidNmaeProductService isValidNmaeProduct;
        public ManageProductsService()
        {
            manageProductsRepo = new ManageProductsRepo();
            isValidNmaeProduct = new IsValidNmaeProductService();
        }
        public OperationResult Add(ProductDto productDto)
        {
            var result = isValidNmaeProduct.IsValdiNameProduct(productDto.Name, productDto.WhoIesale);
            if (!result.IsSuccess)
                return OperationResult.Failed(result.Message);
            manageProductsRepo.Add(new Product
            {
                Name = productDto.Name,
                WhoIesale = productDto.WhoIesale,
                CreationBy = productDto.CreationBy
            });
            return OperationResult.Success(Mesages.Success);
        }
        public OperationResult Update(Product product)
        {
            manageProductsRepo.Update(product);
            return OperationResult.Success(Mesages.Success);
        }
        public OperationResult Delete(int id)
        {
            bool result = manageProductsRepo.Delete(id);
            if (!result)
                return OperationResult.Failed(Mesages.NotDeleted);
            return OperationResult.Success(Mesages.Success);
        }
        public List<Product> GetProducts(string whoIesale) => manageProductsRepo.GetProducts(whoIesale);
        public Product GetProduct(int id) => manageProductsRepo.GetProduct(id);
        public int GetNumberProduct(string name) => manageProductsRepo.GetNumberProduct(name);
    }
}
