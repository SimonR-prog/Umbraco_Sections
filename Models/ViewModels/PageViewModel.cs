using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace Umbraco_Sections.Models.ViewModels;

public class PageViewModel<T> : IBase where T : IBase
{
    protected readonly T Content;
    private readonly IUmbracoContextAccessor _umbracoContextAccessor;
    private StartPage content;

    public PageViewModel(T content, IUmbracoContextAccessor umbracoContextAccessor)
    {
        Content = content;
        _umbracoContextAccessor = umbracoContextAccessor;
        Culture = GetCulture();
    }

    public PageViewModel(StartPage content)
    {
        this.content = content;
    }

    private string GetCulture()
    {
        if (_umbracoContextAccessor.TryGetUmbracoContext(out var context))
        {
            var culture = context.PublishedRequest?.Culture?.ToString();
            if (!string.IsNullOrWhiteSpace(culture))
                return culture;
        }
        return "sv-SE";
    }

    public StartPage StartPage
    {
        get
        {
            if (_umbracoContextAccessor.TryGetUmbracoContext(out var context))
            {
                var contentCache = context.Content;
                return contentCache.GetAtRoot().DescendantsOrSelf<StartPage>().FirstOrDefault();
            }

            return null!;
        }
    }

    public string Culture { get; }
    public string MetaDescription => Content.MetaDescription;
    public int Id => Content.Id;
    public string Name => Content.Name;
    public string? UrlSegment => Content.UrlSegment;
    public int SortOrder => Content.SortOrder;
    public int Level => Content.Level;
    public string Path => Content.Path;
    public int? TemplateId => Content.TemplateId;
    public int CreatorId => Content.CreatorId;
    public DateTime CreateDate => Content.CreateDate;
    public int WriterId => Content.WriterId;
    public DateTime UpdateDate => Content.UpdateDate;
    public IReadOnlyDictionary<string, PublishedCultureInfo> Cultures => Content.Cultures;
    public PublishedItemType ItemType => Content.ItemType;
    public IPublishedContent? Parent => Content.Parent;
    public IEnumerable<IPublishedContent> Children => Content.Children;
    public IPublishedContentType ContentType => Content.ContentType;
    public Guid Key => Content.Key;
    public IEnumerable<IPublishedProperty> Properties => Content.Properties;
    public IPublishedProperty? GetProperty(string alias) => Content.GetProperty(alias);
    public bool IsDraft(string? culture = null) => Content.IsDraft(culture);
    public bool IsPublished(string? culture = null) => Content.IsPublished(culture);
}
