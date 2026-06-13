using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service.DTO
{
    public class ProductsForUserDto
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int ProductId { get; set; }
        public ProductsUser ProductUser { get; set; }
        public string DateCreationProduct { get; set; }
    }
}
