namespace Umbraco_Sections.Models.Result;

public class ContactResult : BaseResult
{
    // TRUE
    public static ContactResult Ok()
    {
        return new ContactResult { Success = true, StatusCode = 200 };
    }
    public static ContactResult Created()
    {
        return new ContactResult { Success = true, StatusCode = 201 };
    }

    // FALSE
    public static ContactResult BadRequest(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 400, Message = message };
    }
    public static ContactResult Unauthorized(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 401, Message = message };
    }
    public static ContactResult Forbidden(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 403, Message = message };
    }
    public static ContactResult NotFound(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 404, Message = message };
    }
    public static ContactResult AlreadyExists(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 409, Message = message };
    }
    public static ContactResult Error(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 500, Message = message };
    }
    public static ContactResult BadGateway(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 502, Message = message };
    }
    public static ContactResult ServiceUnavailable(string? message)
    {
        return new ContactResult { Success = false, StatusCode = 504, Message = message };
    }

}
public class ContactResult<T> : BaseResult<T> where T : class
{
    // TRUE
    public static ContactResult<T> Ok(T? content)
    {
        return new ContactResult<T> { Success = true, StatusCode = 200, Content = content };
    }

    // FALSE
    public static ContactResult<T> BadRequest(string? message, T? content)
    {
        return new ContactResult<T> { Success = false, StatusCode = 400, Message = message, Content = content };
    }
    public static ContactResult<T> NotFound(string? message, T? content)
    {
        return new ContactResult<T> { Success = false, StatusCode = 404, Message = message, Content = content };
    }
    public static ContactResult<T> AlreadyExists(string? message, T? content)
    {
        return new ContactResult<T> { Success = false, StatusCode = 409, Message = message, Content = content };
    }
    public static ContactResult<T> Error(string? message, T? content)
    {
        return new ContactResult<T> { Success = false, StatusCode = 500, Message = message, Content = content };
    }
}