using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class Product : BaseClass
    {
        public string Name { get; set; }
        public float? Fare { get; set; }
        public string WhoIesale {  get; set; }
    }
}
