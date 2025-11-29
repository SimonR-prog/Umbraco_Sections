namespace Umbraco_Sections.Models.Entities;

public class ContactEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? Email { get; set; }
    
}
