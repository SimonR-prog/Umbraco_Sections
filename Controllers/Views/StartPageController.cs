using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco_Sections.Models.ViewModels;

namespace Umbraco_Sections.Controllers.Views
{
    public class StartPageController : RenderController
    {
        private IUmbracoContextAccessor _umbracoContextAccessor;
        private ILogger<StartPageController> _logger;

        public StartPageController(ILogger<StartPageController> logger, ILogger<StartPageViewModel> viewModelLogger, ICompositeViewEngine compositeViewEngine, IUmbracoContextAccessor umbracoContextAccessor)
            : base(logger, compositeViewEngine, umbracoContextAccessor)
        {
            _umbracoContextAccessor = umbracoContextAccessor;
            _logger = logger;
        }

        public override IActionResult Index()
        {
            if (CurrentPage is StartPage startPage)
            {
                var viewModel = new StartPageViewModel(startPage, _umbracoContextAccessor);

                return CurrentTemplate(viewModel);
            }

            _logger.LogError("Something went wrong trying to access the start page.");
            return NotFound();
        }
    }
}
