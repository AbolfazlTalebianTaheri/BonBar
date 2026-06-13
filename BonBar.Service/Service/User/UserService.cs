using BonBar.DataAccessLayer;
using BonBar.Domain;
using BonBar.Service.DTO;
using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class UserService : IDbResultUser
    {
        UserRepo userRepo;
        IsValidInputUserInfo isValidInputUserInfo;
        public UserService()
        {
            userRepo = new UserRepo();
            isValidInputUserInfo = new IsValidInputUserInfo();
            return;
        }
        public OperationResult Add(UserDto userDto)
        {
            var isValidInput = isValidInputUserInfo.IsValidinput(userDto.UserName, userDto.PhoneNumber, userDto.WhoIesale);
            if (!isValidInput.IsSuccess)
                return OperationResult.Failed(isValidInput.Message);
            userRepo.Add(new User
            {
                UserName = userDto.UserName,
                PhoneNumber = userDto.PhoneNumber,
                WhoIesale = userDto.WhoIesale,
                CreationBy = userDto.CreationBy
            });
            return OperationResult.Success(Mesages.Success);
        }

        public OperationResult Delete(int id)
        {
            userRepo.Delete(id);
            return OperationResult.Success(Mesages.IsSuccessDeleted);
        }
        public List<UserDto> GetUser(string WhoIesale, int id) => userRepo.GetUser(WhoIesale, id)
             .Select(x => new UserDto
             {
                 Id = x.Id,
                 WhoIesale = x.WhoIesale,
                 UserName = x.UserName,
                 PhoneNumber = x.PhoneNumber
             })
             .ToList();
        public List<UserDto> GetUsers(string WhoIesale) => userRepo.GetUsers(WhoIesale)
             .Select(x => new UserDto
             {
                 Id = x.Id,
                 WhoIesale = x.WhoIesale,
                 UserName = x.UserName,
                 PhoneNumber = x.PhoneNumber
             })
             .ToList();
        public List<User> GetUsersForSerche(string whoIesale, string userNameOrPhoneNumber)
        {
            var result = userRepo.GetUsersForSerche(whoIesale, userNameOrPhoneNumber);
            return result
             .Select(x => new User
             {
                 Id = x.Id,
                 UserName = x.UserName,
                 PhoneNumber = x.PhoneNumber,
                 WhoIesale = x.WhoIesale
             }).ToList();
        }
        public OperationResult Update(UserDto userDto)
        {
            var isValidInput = isValidInputUserInfo.IsValidinput(userDto.UserName, userDto.PhoneNumber,userDto.WhoIesale);
            if (!isValidInput.IsSuccess)
                return OperationResult.Failed(isValidInput.Message);
            userRepo.Update(new User
            {
                Id = userDto.Id,
                UserName = userDto.UserName,
                PhoneNumber = userDto.PhoneNumber,
                WhoIesale = userDto.WhoIesale
            });
            return OperationResult.Success(Mesages.Success);
        }
    }
}
