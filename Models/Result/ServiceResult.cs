namespace Umbraco_Sections.Models.Result;

public class ServiceResult : BaseResult
{
    // TRUE
    public static ServiceResult Ok()
    {
        return new ServiceResult { Success = true, StatusCode = 200 };
    }
    public static ServiceResult Created()
    {
        return new ServiceResult { Success = true, StatusCode = 201 };
    }

    // FALSE
    public static ServiceResult BadRequest(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 400, Message = message };
    }
    public static ServiceResult Unauthorized(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 401, Message = message };
    }
    public static ServiceResult Forbidden(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 403, Message = message };
    }
    public static ServiceResult NotFound(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 404, Message = message };
    }
    public static ServiceResult AlreadyExists(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 409, Message = message };
    }
    public static ServiceResult Error(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 500, Message = message };
    }
    public static ServiceResult BadGateway(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 502, Message = message };
    }
    public static ServiceResult ServiceUnavailable(string? message)
    {
        return new ServiceResult { Success = false, StatusCode = 504, Message = message };
    }

}
public class ServiceResult<T> : BaseResult<T> where T : class
{
    // TRUE
    public static ServiceResult<T> Ok(T? content)
    {
        return new ServiceResult<T> { Success = true, StatusCode = 200, Content = content };
    }

    // FALSE
    public static ServiceResult<T> BadRequest(string? message, T? content)
    {
        return new ServiceResult<T> { Success = false, StatusCode = 400, Message = message, Content = content };
    }
    public static ServiceResult<T> NotFound(string? message, T? content)
    {
        return new ServiceResult<T> { Success = false, StatusCode = 404, Message = message, Content = content };
    }
    public static ServiceResult<T> AlreadyExists(string? message, T? content)
    {
        return new ServiceResult<T> { Success = false, StatusCode = 409, Message = message, Content = content };
    }
    public static ServiceResult<T> Error(string? message, T? content)
    {
        return new ServiceResult<T> { Success = false, StatusCode = 500, Message = message, Content = content };
    }
}