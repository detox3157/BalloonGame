
using Core.Services.Logger.Base;

namespace GameStates.GameState.Services.GamePlayData
{
    public class GamePlayDataService : IGamePlayDataService
    {
        public int CurrentLevelNumber { get; private set; }

        public void SetCurrentLevelNumber(int levelNumber)
        {
            LogService.LogTopic($"Set current level number to {levelNumber}", LogTopicType.GamePlayData );
            CurrentLevelNumber  = levelNumber;
        }
    }
}
