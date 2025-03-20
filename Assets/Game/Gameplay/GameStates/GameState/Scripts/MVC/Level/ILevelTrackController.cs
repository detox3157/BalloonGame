using System.Threading;
using GameStates.GameState.Mvc.Track;
using UnityEngine;

namespace GameStates.GameState.Mvc.Level
{
    public interface ILevelTrackController
    {
        Awaitable CreateLevelTrack(int levelNumber, CancellationTokenSource cancellationTokenSource);
        void DestroyTrack(bool shouldReleaseFromMemory);
        LevelTrackView CurrentLevelTrackView { get; }
    }
}