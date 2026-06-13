using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class User : BaseClass
    {
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string WhoIesale { get; set; }
        public DateTime CreationTime => DateTime.Now;
        public DateTime? DeletedTime { get; set; }
        public List<ProductsForUser> ProductsForUsers { get; set; }

    }
}
