

using Core.Services.AudioService;
using Core.Services.CommandFactory;

namespace GameStates.GameState.Commands.EntryPoint
{
    public class ExitGamePlayStateCommand : BaseCommand, ICommandVoid
    {
        private ICommandFactory _commandFactory;
        private IAudioService _audioService;

        public override void ResolveDependencies()
        {
            _commandFactory = _diContainer.Resolve<ICommandFactory>();
            _audioService = _diContainer.Resolve<IAudioService>();
        }

        public void Execute()
        {
            
        }
    }
}