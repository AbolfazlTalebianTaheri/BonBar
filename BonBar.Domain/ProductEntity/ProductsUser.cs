using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class ProductsUser : BaseClass
    {
        public string Name { get; set; }
        public int Quantity { get; set; } //منظور تعداد هست
        public float KG { get; set; } // وزن محصول مد نظر هست با وصل دن اینترنت درست شود
        public float Fii { get; set; }
        public float? Fare { get; set; }
        public string CreationDate { get; set; }
        public int ProductId{ get; set; }
        //public int ProductsForUserId { get; set; }
        //public List<ProductsForUser> ProductsForUsers { get; set; }\
        //public int UserId { get; set; }
        //public User User { get; set; }

    }
}
