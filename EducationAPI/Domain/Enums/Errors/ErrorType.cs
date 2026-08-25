using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Errors
{
    public enum ErrorType
    {
        None,         
        Failure,      
        Validation,   
        NotFound,     
        Conflict,     
        Unauthorized, 
        Forbidden     
    }
}
