using Core.Services.AudioService;
using Gameplay.GamePlayState;
using Gameplay.Initiator;
using Gameplay.LobbyState;
using Gameplay.Services.Levels;
using UnityEngine;
using Zenject;

namespace Gameplay.Installer
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] AudioClipsScriptableObject _audioClips;
        
        public override void InstallBindings()
        {
            Container.Bind<IGameInitiator>().To<GameInitiator>().AsSingle().NonLazy();
            Container.BindFactory<GamePlayInitatorEnterData, GamePlayState, GamePlayState.Factory>();
            Container.BindInterfacesTo<LevelsDataService>().AsSingle().NonLazy();
            Container.BindFactory<LobbyInitiatorEnterData, LobbyState, LobbyState.Factory>().AsSingle().NonLazy();
        }
    }
}