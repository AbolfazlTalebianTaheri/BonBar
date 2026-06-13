using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service.DTO
{
    public class UserDto
    {
        public int Id{ get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public int CreationBy { get; set; }
        public string WhoIesale { get; set; }
    }
}
