using UnityEngine;

namespace GameStates.GameState.Commands.ArrowTriggerEnter
{
    public class ArrowTriggerEnterCommandData
    {
        public Collider Collider;

        public ArrowTriggerEnterCommandData(Collider collider)
        {
            Collider = collider;
        }

    }
}
