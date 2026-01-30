namespace ProductApi.Interfaces
{
  public interface ICommonService<T, TI, TU>
  {
    Task<IEnumerable<T>> Get();

    Task<T> GetById(int id);

    Task<T> Add(TI CreateEntityDto);

    Task<T> Update(TU UpdateEntityDto);

    Task<T> DeleteById(int id);
  }
}
