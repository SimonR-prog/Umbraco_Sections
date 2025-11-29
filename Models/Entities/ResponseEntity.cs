namespace Umbraco_Sections.Models.Entities;

public class ResponseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Message { get; set; } = string.Empty;
    public string Contactid { get; set; } = string.Empty;
}
