using UnityEngine;

namespace GameStates.GameState.Mvc.Bubble
{
    [CreateAssetMenu(fileName = "BubblesData", menuName = "Game/BubblesData")]
    public class BubblesConfiguration : ScriptableObject
    {
        public int PopScore = 2;
    }
}
