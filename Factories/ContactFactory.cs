using Umbraco_Sections.Models.Domain;
using Umbraco_Sections.Models.Requests;

namespace Umbraco_Sections.Factories;

public class ContactFactory
{
    public ContactRequest Create(ContactRequestForm requestForm)
    {
        if (requestForm == null)
        {
            return new ContactRequest();
        }

        var request = new ContactRequest()
        {
            Email = requestForm.Email,
            GDPRConsent = requestForm.GDPRConsent,
            Language = requestForm.Language,
            Message = requestForm.Message,
            Name = requestForm.Name,
        };

        return request;
    }
    
}
