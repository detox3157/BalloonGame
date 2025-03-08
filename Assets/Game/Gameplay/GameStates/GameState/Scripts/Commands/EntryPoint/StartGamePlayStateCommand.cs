using System.Threading;
using Core.MVC.WorldCamera;
using Core.Services.AudioService;
using Core.Services.CommandFactory;
using Gameplay.GamePlayState;
using UnityEngine;

namespace GameStates.GameState.Commands.EntryPoint
{
    public class StartGamePlayStateCommand : BaseCommand, ICommandAsync
    {
        private ICommandFactory _commandFactory;
        private IWorldCameraController _worldCameraController;
        private IAudioService _audioService;

        private GamePlayInitatorEnterData _enterData; // kept this for future use

        public StartGamePlayStateCommand SetEnterData(GamePlayInitatorEnterData enterData)
        {
            _enterData = enterData;
            return this;
        }
        
        public override void ResolveDependencies()
        {
            _commandFactory = _diContainer.Resolve<ICommandFactory>();
            _worldCameraController = _diContainer.Resolve<IWorldCameraController>();
            _audioService = _diContainer.Resolve<IAudioService>();
        }

        public async Awaitable Execute(CancellationTokenSource cancellationTokenSource)
        {
            _audioService.PlayAudio(AudioClipType.GamePlayBGMusic, AudioChannelType.Master, AudioPlayType.Loop);
        }
    }
}