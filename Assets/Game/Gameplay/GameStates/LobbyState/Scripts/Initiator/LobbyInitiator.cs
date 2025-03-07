using System.Threading;
using Core.Initiator.Base;
using Core.Services;
using Core.Services.CommandFactory;
using Core.Services.SceneService;
using Core.Utils;
using Gameplay.LobbyState;
using GameStates.LobbyState.Commands.EntryPoint;
using UnityEngine;

namespace GameStates.LobbyState.Initiator
{
    public class LobbyInitiator : ISceneInitiator, ILobbyInitiator
    {
        private readonly ICommandFactory _commandFactory;
        private readonly ISceneInitiatorsService _sceneInitiatorsService;
        public SceneType SceneType => SceneType.LobbyScene;


        public LobbyInitiator(ICommandFactory commandFactory, ISceneInitiatorsService sceneInitiatorsService)
        {
            _sceneInitiatorsService = sceneInitiatorsService;
            _commandFactory = commandFactory;
            _sceneInitiatorsService.RegisterInitiator(this);
        }

        public async Awaitable LoadEntryPoint(IInitiatorEnterData enterDataObject, CancellationTokenSource cancellationTokenSource)
        {
            var enterData = (LobbyInitiatorEnterData)enterDataObject;
            await _commandFactory.CreateCommandAsync<EnterLobbyStateCommand>().SetEnterData(enterData).Execute(cancellationTokenSource);
        }

        public Awaitable StartEntryPoint(IInitiatorEnterData enterDataObject, CancellationTokenSource cancellationTokenSource)
        {
            return AwaitableUtils.CompletedTask;
        }

        public Awaitable InitExitPoint(CancellationTokenSource cancellationTokenSource)
        {
            _sceneInitiatorsService.UnregisterInitiator(this);
            _commandFactory.CreateCommandVoid<ExitLobbyStateCommand>().Execute();
            return AwaitableUtils.CompletedTask;
        }
    }
}