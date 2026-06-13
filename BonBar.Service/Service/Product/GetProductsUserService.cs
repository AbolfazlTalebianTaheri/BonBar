using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Service.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class GetProductsUserService
    {
        GetProductsUserRepo getProductsUserRepo;
        public GetProductsUserService() => getProductsUserRepo = new GetProductsUserRepo(); // Constractor
        public string CreationDate { get; set; }
        public List<ProductsUser> GetInfoProductsInDate(UserInfoDto userInfoDto) =>
            getProductsUserRepo.GetProducts(new InfoGetProducts()
            {
                PhoneNumber = userInfoDto.PhoneNumber,
                WhoIesale = userInfoDto.WhoIesale,
                Date =userInfoDto.Date
            });
    }
}
