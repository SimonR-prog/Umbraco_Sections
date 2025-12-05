namespace Umbraco_Sections.Models.Domain;

public class ContactRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string Message { get; set; } = null!;
    public string Language { get; set; } = null!;
    public bool GDPRConsent { get; set; }
}
