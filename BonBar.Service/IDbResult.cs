using BonBar.Service.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public interface IDbResultUser
    {
        OperationResult Add(UserDto userDto);
        OperationResult Update(UserDto userDto);
        OperationResult Delete(int id);
        List<UserDto> GetUsers(string whoBarFroshi);
    }
}
