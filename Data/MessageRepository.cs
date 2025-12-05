using NPoco;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Models.Entities;

namespace Umbraco_Sections.Data
{
    public class MessageRepository : BaseRepository<MessageEntity>, IMessageRepository
    {
        public MessageRepository(IDatabase database, ILogger<MessageRepository> logger) : base(database, logger)
        {
        }
    }
}
