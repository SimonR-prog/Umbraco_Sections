using Umbraco_Sections.Models.Entities;
using Umbraco_Sections.Models.ViewModels;

namespace Umbraco_Sections.Factories;

public class ContactMessageViewModelFactory
{
    public static ContactMessageViewModel Create(ContactEntity entity)
    {
        if (entity == null)
        {
            return new ContactMessageViewModel();
        }

        var messageViewModel = new ContactMessageViewModel()
        {
            Id = entity.Id.ToString(),
            HasResponded = entity.HasResponded,
            SubmittedAt = entity.ConsentDateTime,
            HrNotified = entity.HrNotified,
            Message = entity.Message
        };

        if (string.IsNullOrEmpty(entity.EncryptedEmail))
        {
            messageViewModel.Respond = false;
        }
        else
        {
            messageViewModel.Respond = true;
        }

        return messageViewModel;
    }

}
