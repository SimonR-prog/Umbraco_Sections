using System.ComponentModel.DataAnnotations;

namespace Umbraco_Sections.Models.Settings;

public class MailjetSettings
{
    [Required]
    public string SmtpHost { get; set; } = string.Empty;

    [Required]
    public int Port { get; set; }

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Required]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string FromEmail { get; set; } = string.Empty;
}
