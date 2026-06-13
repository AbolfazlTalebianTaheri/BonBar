using BonBar.Service.DTO;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class IsValidInputInfoProduct
    {
        private bool IsValidNameProduct(string productName)
        {
            if (string.IsNullOrEmpty(productName))
                return false;
            return true;
        }
        private bool IsValidQuantityProduct(int productQuantity)
        {
            if(string.IsNullOrEmpty(productQuantity.ToString()) || productQuantity==0)
                return false;
            return true;
        }
        private bool IsValidKG_ProductsProduct(float productKG_Products)
        {
            if (string.IsNullOrEmpty(productKG_Products.ToString()) || productKG_Products == 0)
                return false;
            return true;
        }
        private bool IsValidFiiProduct(float productFii)
        {
            if (string.IsNullOrEmpty(productFii.ToString()) || productFii == 0)
                return false;
            return true;
        }
        public OperationResult IsValidInputProductInfo(ProductsUserDto productsUserDto)
        {
            if (!IsValidNameProduct(productsUserDto.Name))
                return OperationResult.Failed(Mesages.CanNotInputNameProductNull);
            if (!IsValidQuantityProduct(productsUserDto.Quantity))
                return OperationResult.Failed(Mesages.CanNotInputQuantityProductNull);
            if (!IsValidKG_ProductsProduct(productsUserDto.KG))
                return OperationResult.Failed(Mesages.CanNotInputKG_ProductsProductNull);
            if (!IsValidFiiProduct(productsUserDto.Fii))
                return OperationResult.Failed(Mesages.CanNotInputFiiProductNull);
            return OperationResult.Success(Mesages.Success);
        }
    }
}
