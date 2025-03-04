
using System.Threading;
using Gameplay.Services.Levels.ScriptableObjects;
using UnityEngine;

namespace Gameplay.Services.Levels
{
    public interface ILevelsDataService
    {
        int MaxLevelNumberReached { get; }
        Awaitable LoadLevelsData(CancellationTokenSource cancellationTokenSource);
        int GetLevelsAmount();
        LevelData GetLevelData(int levelNumber);
        LevelData[] GetAllLevelsData();
        void SetLastSavedLevel(int levelNumber);
    }
}