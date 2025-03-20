using GameStates.GameState.Initiator;
using GameStates.GameState.Mvc.Arrow;
using GameStates.GameState.Mvc.Balloon;
using GameStates.GameState.Mvc.Bubble;
using GameStates.GameState.Mvc.GameInputActions;
using GameStates.GameState.Mvc.GamePlayUi;
using GameStates.GameState.Mvc.Level;
using GameStates.GameState.Mvc.Score;
using GameStates.GameState.Mvc.ScoreFX;
using GameStates.GameState.Services.GamePlayData;
using GameStates.GameState.Services.LevelCancellationToken;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace GameStates.GameState.Installer
{
    public class GamePlayInstaller : MonoInstaller
    {
        [SerializeField] private BalloonsConfiguration _balloonsConfiguration;
        [SerializeField] private BubblesConfiguration _bubblesConfiguration;
        [SerializeField] private ArrowMovementConfiguration _arrowMovementConfiguration;
        [SerializeField] private GamePlayUiView _gamePlayUiView;
        [SerializeField] private ArrowView _arrowViewPrefab;
        [SerializeField] private ScoreGainedFXView _scoreGainedFXViewPrefab;
        [SerializeField] private Volume _postProcessVolume;

        public override void InstallBindings()
        {
            BindServices();
            BindControllers();
        }

        private void BindServices()
        {
            Container.BindInterfacesTo<LevelCancellationTokenService>().AsSingle().NonLazy();
            Container.Bind<IGamePlayInitiator>().To<GamePlayInitiator>().AsSingle().NonLazy();
            Container.BindInterfacesTo<GamePlayDataService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<ScoreDataService>().AsSingle().NonLazy();
        }

        private void BindControllers()
        {
            Container.BindInterfacesTo<ArrowController>().AsSingle().WithArguments(_arrowMovementConfiguration, _arrowViewPrefab, _arrowJumpBurstFXViewPrefab).NonLazy();
            Container.BindInterfacesTo<GamePlayUiController>().AsSingle().WithArguments(_gamePlayUiView).NonLazy();
            Container.BindInterfacesTo<LevelTrackController>().AsSingle().NonLazy();
            Container.BindInterfacesTo<ScoreFXController>().AsSingle().WithArguments(_scoreGainedFXViewPrefab).NonLazy();
            Container.BindInterfacesTo<BalloonsController>().AsSingle().WithArguments(_balloonsConfiguration).NonLazy();
            Container.BindInterfacesTo<BubblesController>().AsSingle().WithArguments(_bubblesConfiguration).NonLazy();
            Container.BindInterfacesTo<GameInputActionsController>().AsSingle().NonLazy();
        }
    }
}