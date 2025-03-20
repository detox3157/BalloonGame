using Core.Services.CommandFactory;
using GameStates.GameState.Mvc.Balloon;
using UnityEngine;

namespace GameStates.GameState.Commands.ArrowTriggerEnter
{
    public class ArrowTriggerEnterCommand : BaseCommand, ICommandVoid
    {
        private Collider _collider;

        public ArrowTriggerEnterCommand SetEnterData(ArrowTriggerEnterCommandData enterCommandData)
        {
            _collider = enterCommandData.Collider;
            return this;
        }

        public override void ResolveDependencies()
        {
            
        }

        public void Execute()
        {
            var otherPopableView = _collider.GetComponent<PopableView>();

            if (otherPopableView != null)
            {
                otherPopableView.Pop(_collider.bounds.center);
            }
        }
    }
}
