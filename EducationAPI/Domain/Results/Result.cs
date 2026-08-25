using Domain.Enums;
using Domain.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Results
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public AppMessageCodes Code { get; set; }
        public ErrorType Error { get; set; }

        public static Result<T> Success(AppMessageCodes Code, T data )
        {
            return new Result<T> { IsSuccess = true, Data = data, Code = Code, Error = ErrorType.None };
        }

        public static Result<T> Fail(AppMessageCodes Code, ErrorType errorType = ErrorType.Failure)
        {
            return new Result<T> { IsSuccess = false, Code = Code, Error = errorType };
        }
    }
}
