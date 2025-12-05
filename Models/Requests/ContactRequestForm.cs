namespace Umbraco_Sections.Models.Requests;

public class ContactRequestForm
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string Message { get; set; } = null!;
    public string Language { get; set; } = null!;
    public bool GDPRConsent { get; set; }
    public string? Honeypot { get; set; }
}

