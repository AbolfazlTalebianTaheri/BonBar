using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class Admin
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string NameWhoIesale { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsDeleted { get; set; }
    }
}
