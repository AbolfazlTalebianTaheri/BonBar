using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Service.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class AdminService
    {
        AdminRepo adminRepo;
        public AdminService() => adminRepo = new AdminRepo();
        public async Task<bool> IsvalidLoginAdminAsync(string whoIesale, string phoneNumber) => 
            await adminRepo.IsValidLoginAdminAsync(whoIesale, phoneNumber);
    }
}
