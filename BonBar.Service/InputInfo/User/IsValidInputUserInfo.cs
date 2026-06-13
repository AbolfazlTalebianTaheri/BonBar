using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Service.DTO;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class IsValidInputUserInfo
    {
        UserRepo userRepo;
        public IsValidInputUserInfo() => // Constractor
            userRepo = new UserRepo();
        private OperationResult IsValidUserNameUser(string userName)
        {
            if (string.IsNullOrEmpty(userName)) return OperationResult.Failed(Mesages.NullUserName);
            return OperationResult.Success(Mesages.Success);
        }
        private OperationResult IsValidUserPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber)) return OperationResult.Failed(Mesages.NullPhoneNumber);
            return OperationResult.Success(Mesages.Success);
        }
        private OperationResult IsDuplicateUser(string phoneNumber, string whoIesale)
        {
            var result = userRepo.DuplicateUser(phoneNumber, whoIesale);
            if (result)
                return OperationResult.Failed(Mesages.DuplicatePhoneNumber);
            return OperationResult.Success(Mesages.Success);
        }
        public OperationResult IsValidinput(string userName, string phoneNumber, string whoIesale)
        {
            OperationResult result;
            result = IsValidUserNameUser(userName);
            if (!result.IsSuccess)
                return OperationResult.Failed(result.Message);
            result = IsValidUserPhoneNumber(phoneNumber);
            if (!result.IsSuccess)
                return OperationResult.Failed(result.Message);
            result = IsDuplicateUser(phoneNumber , whoIesale);
            if (!result.IsSuccess)
                return OperationResult.Failed(result.Message);
            return OperationResult.Success(Mesages.Success);
        }
    }
}
