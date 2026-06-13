using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service.DTO
{
    public class ProductDto : BaseClassDto
    {
        public int CreationBy { get; set; }
        public string WhoIesale { get; set; }
    }
}
