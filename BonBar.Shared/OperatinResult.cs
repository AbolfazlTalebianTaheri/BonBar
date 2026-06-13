using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class OperatinResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public static OperatinResult Success(string message)
        {
            return new OperatinResult { IsSuccess = true, Message = message };
        }
        public static OperatinResult Failed(string message)
        {
            return new OperatinResult { IsSuccess = false, Message = message };
        }
    }
    public class OperatinResult<T> : OperatinResult
    {
        public T Data { get; set; }
        public static OperatinResult<T> Success<T>(string message,T data)
        {
            return new OperatinResult<T> { IsSuccess = true, Message = message , Data = data };
        }
        public static OperatinResult Failed<T>(string message)
        {
            return new OperatinResult<T> { IsSuccess = false, Message = message};
        }
    }
}
