using System.Threading;
using Core.MVC.WorldCamera;
using Core.Services.CommandFactory;
using GameStates.GameState.Services.LevelCancellationToken;
using GameStates.GameState.Mvc.Arrow;
using GameStates.GameState.Mvc.GameInputActions;
using GameStates.GameState.Mvc.Level;
using GameStates.GameState.Mvc.Score;
using GameStates.GameState.Services.PostProcessing;

namespace GameStates.GameState.Commands
{
    public class DisposeLevelCommand : BaseCommand, ICommandVoid
    {
        private ILevelTrackController _levelTrackController;
        private IScoreDataService _scoreDataService;
        private IArrowController _arrowController;
        private IWorldCameraController _iWorldCameraController;
        private ILevelCancellationTokenService _levelCancellationTokenService;
        private IPostProcessingService _postProcessingService;
        private IGameInputActionsController _gameInputActionsController;
        
        private bool _shouldReleaseFromMemory;

        public DisposeLevelCommand SetShouldReleaseAssetsFromMemory(bool shouldReleaseFromMemory)
        {
            _shouldReleaseFromMemory = shouldReleaseFromMemory;
            return this;
        }
        
        public override void ResolveDependencies()
        {
            _levelTrackController = _diContainer.Resolve<ILevelTrackController>();
            _scoreDataService = _diContainer.Resolve<IScoreDataService>();
            _arrowController = _diContainer.Resolve<IArrowController>();
            _iWorldCameraController = _diContainer.Resolve<IWorldCameraController>();
            _levelCancellationTokenService = _diContainer.Resolve<ILevelCancellationTokenService>();
            _postProcessingService = _diContainer.Resolve<IPostProcessingService>();
            _gameInputActionsController = _diContainer.Resolve<IGameInputActionsController>();
        }
        
        public void Execute()
        {
            _levelCancellationTokenService.CancelCancellationToken();
            _gameInputActionsController.UnregisterAllInputListeners();
            _levelTrackController.DestroyTrack(_shouldReleaseFromMemory);
            _scoreDataService.ResetScore();
            _arrowController.ResetController();
            _iWorldCameraController.StopFollowTarget();
            _postProcessingService.SetAreAllPostProcessingActive(false);
        }
    }
}
