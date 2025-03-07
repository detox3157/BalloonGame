using System.Threading;
using Core.Services.CommandFactory;
using Core.Utils;
using Gameplay.LobbyState;
using GameStates.LobbyState.UI;
using UnityEngine;

namespace GameStates.LobbyState.Commands.EntryPoint
{
    public class EnterLobbyStateCommand: BaseCommand, ICommandAsync
    {
        private ILevelsButtonsController _levelsButtonsController;
        private ILobbyUiCanvasController _lobbyUiCanvasController;
        private LobbyInitiatorEnterData _enterData;

        public EnterLobbyStateCommand SetEnterData(LobbyInitiatorEnterData enterData)
        {
            _enterData = enterData;
            return this;
        }
        
        public override void ResolveDependencies()
        {
            _levelsButtonsController = _diContainer.Resolve<ILevelsButtonsController>();
            _lobbyUiCanvasController = _diContainer.Resolve<ILobbyUiCanvasController>();
        }

        public Awaitable Execute(CancellationTokenSource cancellationTokenSource)
        {
            _lobbyUiCanvasController.InitEntryPoint();
            _levelsButtonsController.InitEntryPoint();
            return AwaitableUtils.CompletedTask;
        }
    }
}
