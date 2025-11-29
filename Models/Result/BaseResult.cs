namespace Umbraco_Sections.Models.Result
{
    public class BaseResult
    {
        public bool Success { get; protected set; }
        public int StatusCode { get; protected set; }
        public string? Message { get; protected set; }
    }
    public class BaseResult<T> : BaseResult where T : class
    {
        public T? Content { get; protected set; }
    }
}
