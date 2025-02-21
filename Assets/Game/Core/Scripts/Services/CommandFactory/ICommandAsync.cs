using System.Threading;
using UnityEngine;

namespace Core.Services.CommandFactory
{
    public interface ICommandAsync : IBaseCommand
    {
        Awaitable Execute(CancellationTokenSource cancellationTokenSource);
    }
}