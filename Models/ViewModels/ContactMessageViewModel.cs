namespace Umbraco_Sections.Models.ViewModels;

public class ContactMessageViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public bool Respond { get; set; } = false;
    public bool HasResponded { get; set; }
    public bool HrNotified { get; set; }
}
