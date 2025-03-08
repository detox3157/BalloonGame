namespace GameStates.GameState.Services.GamePlayData
{
    public interface IGamePlayDataService
    {
        int CurrentLevelNumber { get; }
        void SetCurrentLevelNumber(int levelNumber);
    }
}
