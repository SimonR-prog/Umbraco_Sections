using Umbraco_Sections.Models.Result;

namespace Umbraco_Sections.Data.Interfaces
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<RepoResult> DeleteEntityAsync(TEntity entity);
        Task<RepoResult<IEnumerable<TEntity>>> GetAllAsync();
        Task<RepoResult<TEntity>> GetByIdAsync(object id);
        Task<RepoResult> InsertAsync(TEntity entity);
        Task<RepoResult> UpdateAsync(TEntity entity);
    }
}