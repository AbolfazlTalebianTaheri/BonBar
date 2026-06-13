using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class IsValidNmaeProductService
    {
        ManageProductsRepo productsRepo;
        public IsValidNmaeProductService() => productsRepo = new ManageProductsRepo(); // Constractor
        private bool IsNullNameProduct(string nameProduct) => string.IsNullOrEmpty(nameProduct);
        private bool DuplicateNameProduct(string nameProduct ,string whoIesale) =>
            productsRepo.IsThereProducts(nameProduct,whoIesale);
        public OperationResult IsValdiNameProduct(string nameProduct , string whoIesale)
        {
            if (IsNullNameProduct(nameProduct))
                return OperationResult.Failed(Mesages.CanNotInputNullNameProduct);
            if (DuplicateNameProduct(nameProduct, whoIesale))
                return OperationResult.Failed(Mesages.IsDuplicateNameProduct);
            return OperationResult.Success(Mesages.Success);
        }
    }
}
