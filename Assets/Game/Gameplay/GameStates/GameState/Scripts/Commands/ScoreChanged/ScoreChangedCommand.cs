using Core.Services.CommandFactory;
using GameStates.GameState.Mvc.GamePlayUi;
using GameStates.GameState.Mvc.Score;

namespace GameStates.GameState.Commands.ScoreChanged
{
    public class ScoreChangedCommand : BaseCommand, ICommandVoid
    {
        private ScoreChangedCommandData _commandData;
        private IScoreDataService _scoreDataService;
        private IGamePlayUiController _gamePlayUiController;
        
        public ScoreChangedCommand SetData(ScoreChangedCommandData commandData)
        {
            _commandData = commandData;
            return this;
        }
        
        public override void ResolveDependencies()
        {
            _scoreDataService = _diContainer.Resolve<IScoreDataService>();
            _gamePlayUiController = _diContainer.Resolve<IGamePlayUiController>();
        }

        public void Execute()
        {
            _scoreDataService.AddScore((int)_commandData.ScoreAdded);
            _gamePlayUiController.UpdateScore(_scoreDataService.PlayerScore);
        }
    }
}
