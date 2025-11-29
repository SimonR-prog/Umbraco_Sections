namespace Umbraco_Sections.Models.Entities;

public class MessageEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Message { get; set; } = null!;
    public string Language { get; set; } = null!;



    public int? ContactId { get; set; }
}
