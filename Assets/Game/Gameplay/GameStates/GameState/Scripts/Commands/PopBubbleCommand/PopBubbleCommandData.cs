using UnityEngine;

namespace GameStates.GameState.Commands.PopBubbleCommand
{
    public class PopBubbleCommandData
    {
        public Vector3 Position;

        public PopBubbleCommandData(Vector3 position)
        {
            Position = position;
        }
    }
}
