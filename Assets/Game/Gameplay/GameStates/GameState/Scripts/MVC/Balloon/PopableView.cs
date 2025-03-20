using UnityEngine;

namespace GameStates.GameState.Mvc.Balloon
{
    public abstract class PopableView : MonoBehaviour
    {
        public abstract void Pop(Vector3 popPosition);
    }
}
