using Umbraco_Sections.Models.Entities;
using Umbraco_Sections.Models.ViewModels;

namespace Umbraco_Sections.Factories;

public class ContactViewModelFactory
{
    public static ContactViewModel Create(ContactEntity entity)
    {
        if (entity == null)
        {
            return new ContactViewModel();
        }

        var viewModel = new ContactViewModel()
        {

        };

        return viewModel;
    }
}
