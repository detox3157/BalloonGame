using System.Threading;
using UnityEngine;

namespace Core.Helpers.Pools
{
    public interface IPoolAsync<T> where T : IPoolable
    {
        Awaitable InitPool(CancellationTokenSource cancellationTokenSource);
        Awaitable<T> Spawn(CancellationTokenSource cancellationTokenSource);
    }
}