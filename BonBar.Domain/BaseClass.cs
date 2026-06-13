using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Domain
{
    public class BaseClass 
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? LastModificationTime { get; set; } 
        public int CreationBy { get; set; }
    }
}
