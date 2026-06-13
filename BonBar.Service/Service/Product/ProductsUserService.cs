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
    public class ProductsUserService
    {
        ProductsUserRepo productRepo;
        public ProductsUserService() => productRepo = new ProductsUserRepo(); // Constractor
        public OperationResult AddProductForUser(ProductsUserDto productsUserDto, string phoneNumber, string whoIesale)
        {
            bool isSuccess = productRepo.AddProductForUser(new ProductsUser
            {
                Id = productsUserDto.Id,
                KG = productsUserDto.KG,
                Fii = productsUserDto.Fii,
                Name = productsUserDto.Name,
                Quantity = productsUserDto.Quantity,
                ProductId = productsUserDto.ProductId,
                CreationBy = productsUserDto.CreationBy,
                CreationDate = productsUserDto.CreationDate,
                Fare = productsUserDto.Fare * productsUserDto.Quantity
            }, phoneNumber, whoIesale);
            if (isSuccess)
                return OperationResult.Success(Mesages.Success);
            return OperationResult.Failed(Mesages.SavenotSuccess);
        }
        public List<ProductsUserDto> GetProductsUser(string phoneNumber, string whoIesale , string date = null)
        {
            if(date != null)
            {
                return productRepo.GetProductsUser(phoneNumber, whoIesale,date)
                .Select(x => new ProductsUserDto
                {
                    Id = x.Id,
                    KG = x.KG,
                    Fii = x.Fii,
                    Name = x.Name,
                    Fare = x.Fare,
                    Quantity = x.Quantity,
                    CreationDate = x.CreationDate,
                }).ToList();
            }
           return productRepo.GetProductsUser(phoneNumber, whoIesale)
                .Select(x => new ProductsUserDto
                {
                    Id = x.Id,
                    KG = x.KG,
                    Fii = x.Fii,
                    Name = x.Name,
                    Fare = x.Fare,
                    Quantity = x.Quantity,
                    CreationDate = x.CreationDate,
                }).ToList();
        }
        public OperationResult DeleteProductUser(int idUser,int idProduct)
        {
            productRepo.Delete(idUser,idProduct);
            return OperationResult.Failed(Mesages.NotDeleted);
        }

        public OperationResult Update(ProductsUserDto productsUserDto, int idProduct, int idUser)
        {
            bool isSuccess = productRepo.Update(new ProductsUser
            {
                Id = productsUserDto.Id,
                KG = productsUserDto.KG,
                Fii = productsUserDto.Fii,
                Name = productsUserDto.Name,
                Quantity = productsUserDto.Quantity,
                ProductId = productsUserDto.ProductId,
                CreationBy = productsUserDto.CreationBy,
                CreationDate = productsUserDto.CreationDate,
                Fare = productsUserDto.Fare * productsUserDto.Quantity
            }, idProduct,idUser);
            if (isSuccess)
                return OperationResult.Success(Mesages.UpdateSuccess);
            return OperationResult.Failed(Mesages.NotSuccess);
        }
    }
}
