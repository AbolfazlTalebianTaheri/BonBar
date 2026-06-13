using BonBar.DataAccessLayer;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class LoginUser
    {
        CheckLoginUserRepo checkLoginUser;
        public LoginUser() => checkLoginUser = new CheckLoginUserRepo(); // Constractor
        public async Task<OperationResult<int>> IsLoginUser(string phoneNumber, string whoIesaleService)
        {
            var isLoginUser = await checkLoginUser.IsLoginUser(phoneNumber, whoIesaleService);
            if (isLoginUser.IsSuccess)
                return OperationResult<int>.Success<int>(Mesages.LoginIsSuccess,isLoginUser.Data);
            return OperationResult<int>.Failed(Mesages.NotFoundUser);
        }
    }
}
