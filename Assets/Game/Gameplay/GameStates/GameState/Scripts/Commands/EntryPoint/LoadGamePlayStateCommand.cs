using System.Threading;
using Core.MVC.WorldCamera;
using Core.Services.AudioService;
using Core.Services.CommandFactory;
using Gameplay.GamePlayState;
using UnityEngine;

namespace GameStates.GameState.Commands.EntryPoint
{
    public class LoadGamePlayStateCommand : BaseCommand, ICommandAsync
    {
        private IAudioService _audioService;
        private ICommandFactory _commandFactory;
        private IWorldCameraController _worldCameraController;

        private GamePlayInitatorEnterData _enterData;

        public LoadGamePlayStateCommand SetEnterData(GamePlayInitatorEnterData enterData)
        {
            _enterData = enterData;
            return this;
        }
        
        public override void ResolveDependencies()
        {
            _audioService = _diContainer.Resolve<IAudioService>();
            _commandFactory = _diContainer.Resolve<ICommandFactory>();
        }
        
        public async Awaitable Execute(CancellationTokenSource cancellationTokenSource)
        {
            
        }
    }
}