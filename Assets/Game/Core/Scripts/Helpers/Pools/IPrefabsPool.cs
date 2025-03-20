namespace Core.Helpers.Pools
{
    public interface IPreafabsPool<T> : IPool<T> where T : IPoolable
    {
    }
}
