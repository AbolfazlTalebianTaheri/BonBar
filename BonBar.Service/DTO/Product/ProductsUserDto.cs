using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service.DTO
{
    public class ProductsUserDto : BaseClassDto
    {
        public int Quantity { get; set; }
        public float KG { get; set; }
        public float Fii { get; set; }
        public float? Fare { get; set; }
        public int CreationBy { get; set; }
        public string CreationDate { get; set; }
        public int ProductId { get; set; }
    }
}
