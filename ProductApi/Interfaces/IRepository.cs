namespace ProductApi.Interfaces
{
  public interface IRepository<TEntity> where TEntity : class
  {
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> GetByIdAsync(int id);
    Task CreateAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    IEnumerable<TEntity> SearchElements(Func<TEntity, bool> filter);
    Task SaveAsync();
  }
}
