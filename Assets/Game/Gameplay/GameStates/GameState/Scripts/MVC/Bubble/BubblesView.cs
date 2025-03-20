using System;
using GameStates.GameState.Mvc.Balloon;
using UnityEngine;

namespace GameStates.GameState.Mvc.Bubble
{
    public class BubblesView : PopableView
    {
        private Action<Vector3> _onBubblePopTriggered;

        public void Setup(Action<Vector3> onBubblePopTriggered)
        {
            _onBubblePopTriggered = onBubblePopTriggered;
        }

        public override void Pop(Vector3 popPosition)
        {
            _onBubblePopTriggered?.Invoke(popPosition);
        }
    }
}
