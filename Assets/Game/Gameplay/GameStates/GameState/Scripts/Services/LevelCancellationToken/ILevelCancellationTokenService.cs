using System.Threading;

namespace GameStates.GameState.Services.LevelCancellationToken
{
    public interface ILevelCancellationTokenService
    {
        CancellationTokenSource CancellationTokenSource { get; }
        void InitCancellationToken();
        void CancelCancellationToken();
    }
}