using Core.Services.CommandFactory;
using GameStates.GameState.Mvc.Arrow;

namespace GameStates.GameState.Commands
{
    public class ShootInputInvokedCommand : BaseCommand, ICommandVoid
    {
        private IArrowController _arrowController;

        public override void ResolveDependencies()
        {
            _arrowController = _diContainer.Resolve<IArrowController>();
        }

        public void Execute()
        {
            _arrowController.TryShoot();
        }
    }
}