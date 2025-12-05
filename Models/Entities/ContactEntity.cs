using NPoco;

namespace Umbraco_Sections.Models.Entities;


[TableName("ContactEntity")]
[PrimaryKey("Id")]
public class ContactEntity
{
    [Column("Id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("EncryptedName")]
    public string EncryptedName { get; set; } = string.Empty;

    [Column("EncryptedEmail")]
    public string EncryptedEmail { get; set; } = string.Empty;

    [Column("Iv")]
    public string Iv { get; set; } = null!;

    [Column("GDPRConsent")]
    public bool GDPRConsent { get; set; }

    [Column("ConsentDateTime")]
    public DateTime ConsentDateTime { get; set; } = DateTime.UtcNow;

    [Column("Message")]
    public string Message { get; set; } = null!;

    [Column("Language")]
    public string Language { get; set; } = string.Empty;

    [Column("HasResponded")]
    public bool HasResponded { get; set; } = false;

    [Column("HrNotified")]
    public bool HrNotified { get; set; } = false;
}



