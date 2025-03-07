using Core.Services.CommandFactory;
using GameStates.LobbyState.UI;

namespace GameStates.LobbyState.Commands.EntryPoint
{
    public class ExitLobbyStateCommand : BaseCommand, ICommandVoid
    {
        private ILevelsButtonsController _levelsButtonsController;
        
        public override void ResolveDependencies()
        {
            _levelsButtonsController = _diContainer.Resolve<ILevelsButtonsController>();
        }

        public void Execute()
        {
            _levelsButtonsController.Dispose();
        }
    }
}
