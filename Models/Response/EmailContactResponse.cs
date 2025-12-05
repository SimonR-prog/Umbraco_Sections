namespace Umbraco_Sections.Models.Response;

public class EmailContactResponse
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string Language { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}