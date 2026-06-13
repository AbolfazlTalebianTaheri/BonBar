using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class ProductsForUser : BaseClass
    {
        public string PhoneNumber { get; set; }
        public string WhoIesale { get; set; }
        public List<ProductsUser> ProductsUser { get; set; } = new List<ProductsUser>();
    }
}
