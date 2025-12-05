namespace Umbraco_Sections.Models.Result;


public class RepoResult : BaseResult
{
    // TRUE
    public static RepoResult Ok()
    {
        return new RepoResult { Success = true, StatusCode = 200 };
    }
    public static RepoResult Created()
    {
        return new RepoResult { Success = true, StatusCode = 201 };
    }

    // FALSE
    public static RepoResult BadRequest(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 400, Message = message };
    }
    public static RepoResult Unauthorized(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 401, Message = message };
    }
    public static RepoResult Forbidden(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 403, Message = message };
    }
    public static RepoResult NotFound(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 404, Message = message };
    }
    public static RepoResult AlreadyExists(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 409, Message = message };
    }
    public static RepoResult Error(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 500, Message = message };
    }
    public static RepoResult BadGateway(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 502, Message = message };
    }
    public static RepoResult ServiceUnavailable(string? message)
    {
        return new RepoResult { Success = false, StatusCode = 504, Message = message };
    }

}
public class RepoResult<T> : BaseResult<T> where T : class
{
    // TRUE
    public static RepoResult<T> Ok(T? content)
    {
        return new RepoResult<T> { Success = true, StatusCode = 200, Content = content };
    }

    // FALSE
    public static RepoResult<T> BadRequest(string? message, T? content)
    {
        return new RepoResult<T> { Success = false, StatusCode = 400, Message = message, Content = content };
    }
    public static RepoResult<T> NotFound(string? message, T? content)
    {
        return new RepoResult<T> { Success = false, StatusCode = 404, Message = message, Content = content };
    }
    public static RepoResult<T> AlreadyExists(string? message, T? content)
    {
        return new RepoResult<T> { Success = false, StatusCode = 409, Message = message, Content = content };
    }
    public static RepoResult<T> Error(string? message, T? content)
    {
        return new RepoResult<T> { Success = false, StatusCode = 500, Message = message, Content = content };
    }
}