namespace Umbraco_Sections.Models.Requests;

public class ContactRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string Message { get; set; } = null!;
    public string Language { get; set; } = null!;
    public string? Honeypot { get; set; }
}
