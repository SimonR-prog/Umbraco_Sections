using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace Umbraco_Sections.Models.ViewModels;

public class StartPageViewModel : PageViewModel<StartPage>
{
    public StartPageViewModel(StartPage content, IUmbracoContextAccessor umbracoContextAccessor) : base(content, umbracoContextAccessor)
    {
        Title = Content.StartPageTitle;

    }

    public string? Title { get; }




}
