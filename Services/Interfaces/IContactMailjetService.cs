using Umbraco_Sections.Models.Response;

namespace Umbraco_Sections.Services.Interfaces
{
    public interface IContactMailjetService
    {
        bool SendEmail(EmailContactResponse emailResponse);
    }
}