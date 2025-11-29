using Umbraco_Sections.Models.Entities;
using Umbraco_Sections.Models.Requests;

namespace Umbraco_Sections.Factories;

public class ContactEntityFactory
{
    public static ContactEntity Create(ContactRequest request)
    {
        if (request == null)
        {
            return new ContactEntity();
        }

        var entity = new ContactEntity()
        {

        };

        return entity;
    }
}