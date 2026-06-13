using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class OperationResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public static OperationResult Success(string message) => 
            new OperationResult { IsSuccess = true, Message = message };
        public static OperationResult Failed(string message) =>
            new OperationResult { IsSuccess = false, Message = message };
    }
    public class OperationResult<T> : OperationResult
    {
        public T Data { get; set; }
        public static OperationResult<T> Success<T>(string message,T data) =>
            new OperationResult<T> { IsSuccess = true, Message = message , Data = data };
        public static OperationResult<T> Failed(string message) =>
            new OperationResult<T> { IsSuccess = false, Message = message};
    }
}
