using System;
using System.Collections.Generic;

namespace SmartStockWebAPI.Common.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public object Errors { get; set; }
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        public static ApiResponse<T> Ok(T data, string message = Constants.SystemMessages.SUCCESS)
        {
            return new ApiResponse<T> { Success = true, StatusCode = 200, Message = message, Data = data, Errors = null };
        }

        public static ApiResponse<T> Created(T data, string message = Constants.SystemMessages.CREATE_SUCCESS)
        {
            return new ApiResponse<T> { Success = true, StatusCode = 201, Message = message, Data = data, Errors = null };
        }
        
        public static ApiResponse<T> Fail(int statusCode, string message, object errors = null)
        {
            return new ApiResponse<T> { Success = false, StatusCode = statusCode, Message = message, Data = default, Errors = errors };
        }
    }

    public class ApiPaginationResponse<T>
    {
        public bool Success { get; set; } = true;
        public int StatusCode { get; set; } = 200;
        public string Message { get; set; } = Constants.SystemMessages.GET_SUCCESS;
        public PaginationData<T> Data { get; set; }
        public object Errors { get; set; } = null;
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public class PaginationData<T>
    {
        public IEnumerable<T> Items { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
