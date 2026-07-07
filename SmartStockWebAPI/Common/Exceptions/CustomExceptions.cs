using System;

namespace SmartStockWebAPI.Common.Exceptions
{
    public class BaseCustomException : Exception
    {
        public int StatusCode { get; }

        public BaseCustomException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }
    
    public class NotFoundException : BaseCustomException
    {
        public NotFoundException(string message = Constants.SystemMessages.NOT_FOUND) : base(message, 404) {}
    }

    public class ValidationException : BaseCustomException
    {
        public ValidationException(string message = Constants.SystemMessages.VALIDATION_FAILED) : base(message, 400) {}
    }

    public class ConflictException : BaseCustomException
    {
        public ConflictException(string message = Constants.SystemMessages.CONFLICT) : base(message, 409) {}
    }

    public class UnauthorizedException : BaseCustomException
    {
        public UnauthorizedException(string message = "Unauthorized") : base(message, 401) {}
    }
}
