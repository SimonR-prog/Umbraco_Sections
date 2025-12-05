using NPoco;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Models.Entities;
namespace Umbraco_Sections.Data;

public class ContactRepository : BaseRepository<ContactEntity>, IContactRepository
{
    public ContactRepository(IDatabase database, ILogger<ContactRepository> logger) : base(database, logger)
    {
    }

}
