using GameStates.LobbyState.Initiator;
using GameStates.LobbyState.UI;
using UnityEngine;
using Zenject;

namespace GameStates.LobbyState.Zenject
{
    public class LobbyInstaller : MonoInstaller
    {
        [SerializeField] private LevelsButtonsView _levelsButtonsView;
        [SerializeField] private LobbyUiCanvasView _lobbyUiCanvasView;

        public override void InstallBindings()
        {
            Container.Bind<ILobbyInitiator>().To<LobbyInitiator>().AsSingle().NonLazy();
            Container.Bind<ILobbyUiCanvasController>().To<LobbyUiCanvasController>().AsSingle().WithArguments(_lobbyUiCanvasView).NonLazy();
            Container.BindInterfacesTo<LevelsButtonsController>().AsSingle().WithArguments(_levelsButtonsView).NonLazy();
        }
    }
}
