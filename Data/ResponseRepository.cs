using NPoco;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Models.Entities;

namespace Umbraco_Sections.Data
{
    public class ResponseRepository : BaseRepository<ResponseEntity>, IResponseRepository
    {
        public ResponseRepository(IDatabase database, ILogger<ResponseRepository> logger) : base(database, logger)
        {
        }
    }
}
