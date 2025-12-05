
using NPoco;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Models.Result;

namespace Umbraco_Sections.Data;

public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    private readonly IDatabase _database;
    private readonly ILogger<BaseRepository<TEntity>> _logger;

    public BaseRepository(IDatabase database, ILogger<BaseRepository<TEntity>> logger)
    {
        _database = database;
        _logger = logger;
    }

    public virtual async Task<RepoResult> InsertAsync(TEntity entity)
    {
        try
        {
            await _database.InsertAsync(entity);

            return RepoResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return RepoResult.Error(ex.Message);
        }
    }

    public virtual async Task<RepoResult<TEntity>> GetByIdAsync(object id)
    {
        try
        {
            var content = await _database.SingleOrDefaultByIdAsync<TEntity>(id);

            return RepoResult<TEntity>.Ok(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return RepoResult<TEntity>.Error(ex.Message, null);
        }
    }

    public virtual async Task<RepoResult<IEnumerable<TEntity>>> GetAllAsync()
    {
        try
        {
            var content = await _database.Query<TEntity>().ToListAsync();

            return RepoResult<IEnumerable<TEntity>>.Ok(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return RepoResult<IEnumerable<TEntity>>.Error(ex.Message, new List<TEntity>());
        }
    }

    public virtual async Task<RepoResult> UpdateAsync(TEntity entity)
    {
        try
        {
            await _database.UpdateAsync(entity);

            return RepoResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return RepoResult.Error(ex.Message);
        }
    }

    public virtual async Task<RepoResult> DeleteEntityAsync(TEntity entity)
    {
        try
        {
            await _database.DeleteAsync(entity);

            return RepoResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return RepoResult.Error(ex.Message);
        }
    }
}
