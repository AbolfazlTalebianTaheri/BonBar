using BonBar.DataAccessLayer;
using BonBar.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class WhoIesaleService
    {
        WhoIesaleRepo whoIesaleRepo;
        public WhoIesaleService() => whoIesaleRepo = new WhoIesaleRepo(); // Constractor
        public async Task<List<WhoIesale>> GetWhoIesalesAsync() => await whoIesaleRepo.GetWhoIesalesAsync();
    }
}
